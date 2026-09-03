using FitLog.Application.DTOs.Message;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace FitLog.API.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly IMessageService _messageService;

    private static readonly Dictionary<string, int> OnlineUsers = new();

    public ChatHub(IMessageService messageService)
    {
        _messageService = messageService;
    }

    private string CurrentUserId =>
    Context.User?.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    public override async Task OnConnectedAsync()
    {
        var userId = CurrentUserId;

        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);

            lock (OnlineUsers)
            {
                OnlineUsers[userId] = OnlineUsers.GetValueOrDefault(userId, 0) + 1;
            }

            await Clients.Others.SendAsync("UserOnline", userId);

            List<string> currentlyOnline;
            lock (OnlineUsers)
            {
                currentlyOnline = OnlineUsers.Keys.Where(id => id != userId).ToList();
            }
            await Clients.Caller.SendAsync("OnlineUsersList", currentlyOnline);
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = CurrentUserId;

        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);

            bool isNowOffline = false;
            lock (OnlineUsers)
            {
                if (OnlineUsers.ContainsKey(userId))
                {
                    OnlineUsers[userId]--;
                    if (OnlineUsers[userId] <= 0)
                    {
                        OnlineUsers.Remove(userId);
                        isNowOffline = true;
                    }
                }
            }

            if (isNowOffline)
            {
                await Clients.Others.SendAsync("UserOffline", userId);
            }
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendMessage(string receiverId, string content, string? replyToMessageId = null)
    {
        var senderId = CurrentUserId;

        var dto = new SendMessageDto { Content = content, ReplyToMessageId = replyToMessageId };
        var message = await _messageService.SendMessageAsync(senderId, receiverId, dto);

        bool receiverOnline;
        lock (OnlineUsers)
        {
            receiverOnline = OnlineUsers.ContainsKey(receiverId);
        }

        if (receiverOnline)
        {
            await _messageService.MarkMessageDeliveredAsync(message.Id);
            message.IsDelivered = true;
        }

        await Clients.Group(receiverId).SendAsync("ReceiveMessage", message);
        await Clients.Group(senderId).SendAsync("ReceiveMessage", message);
    }

    public async Task Typing(string receiverId)
    {
        var senderId = CurrentUserId;
        await Clients.Group(receiverId).SendAsync("UserTyping", senderId);
    }

    public async Task StopTyping(string receiverId)
    {
        var senderId = CurrentUserId;
        await Clients.Group(receiverId).SendAsync("UserStoppedTyping", senderId);
    }

    public bool IsUserOnline(string userId)
    {
        lock (OnlineUsers)
        {
            return OnlineUsers.ContainsKey(userId);
        }
    }
}
