using FitLog.Application.DTOs.Message;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

public class MessageService : IMessageService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;
    private readonly IBlockService _blockService;
    private readonly INotificationService _notificationService;
    private readonly INotificationPreferenceService _notificationPreferenceService;

    public MessageService(
    IUnitOfWork unitOfWork,
    IFileService fileService,
    IBlockService blockService,
    INotificationService notificationService,
    INotificationPreferenceService notificationPreferenceService)
    {
        _unitOfWork = unitOfWork;
        _fileService = fileService;
        _blockService = blockService;
        _notificationService = notificationService;
        _notificationPreferenceService = notificationPreferenceService;
    }

    private async Task<bool> AreConnectedAsync(string userId1, string userId2)
    {
        return await _unitOfWork.Follows.AnyAsync(f =>
        f.IsAccepted &&
        ((f.FollowerId == userId1 && f.FollowingId == userId2) ||
        (f.FollowerId == userId2 && f.FollowingId == userId1)));
    }

    public async Task<MessageResponseDto> SendMessageAsync(string senderId, string receiverId, SendMessageDto dto)
    {
        if (senderId == receiverId)
            throw new ValidationException("Kendinize mesaj gönderemezsiniz.");

        var isBlocked = await _blockService.IsBlockedAsync(senderId, receiverId);
        if (isBlocked)
            throw new UnauthorizedActionException("Bu kullanıcıyla mesajlaşamazsınız.");

        if (string.IsNullOrWhiteSpace(dto.Content) && dto.Media == null)
            throw new ValidationException("Mesaj boş olamaz.");

        if (dto.Content != null && dto.Content.Length > 2000)
            throw new ValidationException("Mesaj en fazla 2000 karakter olabilir.");

        var receiver = await _unitOfWork.Users.GetByIdAsync(receiverId);
        if (receiver == null)
            throw new NotFoundException("User", receiverId);

        var sender = await _unitOfWork.Users.GetByIdAsync(senderId);
        if (sender == null)
            throw new NotFoundException("User", senderId);

        var conversation = await _unitOfWork.Conversations.GetBetweenUsersAsync(senderId, receiverId);

        if (conversation == null)
        {
            var connected = await AreConnectedAsync(senderId, receiverId);

            conversation = new Conversation
            {
                UserOneId = senderId,
                UserTwoId = receiverId,
                IsAccepted = connected,
                InitiatorId = connected ? null : senderId
            };
            await _unitOfWork.Conversations.AddAsync(conversation);
            await _unitOfWork.SaveChangesAsync();
        }
        else if (!conversation.IsAccepted && conversation.InitiatorId != null && conversation.InitiatorId != senderId)
        {
            conversation.IsAccepted = true;
            _unitOfWork.Conversations.Update(conversation);
        }

        // Yanıtlanan mesaj aynı konuşmaya ait olmalı; aksi halde başka bir konuşmadaki
        // mesajın içeriği ReplyToContent üzerinden sızdırılabilirdi.
        if (!string.IsNullOrEmpty(dto.ReplyToMessageId))
        {
            var replied = await _unitOfWork.Messages.GetByIdAsync(dto.ReplyToMessageId);
            if (replied == null || replied.ConversationId != conversation.Id)
                throw new ValidationException("Yanıtlanan mesaj bulunamadı.");
        }

        string? mediaUrl = null;
        string? mediaType = null;
        if (dto.Media != null)
        {
            if (dto.Media.ContentType.StartsWith("audio/"))
            {
                if (dto.Media.Length > 8 * 1024 * 1024)
                    throw new ValidationException("Sesli mesaj boyutu 8MB'ı geçemez.");
                mediaType = "audio";
            }
            else if (dto.Media.ContentType.StartsWith("image/"))
            {
                if (dto.Media.Length > 10 * 1024 * 1024)
                    throw new ValidationException("Fotoğraf boyutu 10MB'ı geçemez.");
                mediaType = "image";
            }
            else
            {
                throw new ValidationException("Sadece fotoğraf veya ses dosyası gönderilebilir.");
            }

            mediaUrl = await _fileService.SaveFileAsync(dto.Media, "messages");
        }

        var message = new Message
        {
            ConversationId = conversation.Id,
            SenderId = senderId,
            Content = dto.Content,
            MediaUrl = mediaUrl,
            MediaType = mediaType,
            ReplyToMessageId = dto.ReplyToMessageId
        };



        await _unitOfWork.Messages.AddAsync(message);

        conversation.LastMessageAt = message.CreatedAt;
        _unitOfWork.Conversations.Update(conversation);

        await _unitOfWork.SaveChangesAsync();

        var preview = !string.IsNullOrWhiteSpace(dto.Content)
        ? (dto.Content.Length > 40 ? dto.Content.Substring(0, 40) + "..." : dto.Content)
        : "📎 Bir medya gönderdi";

        await _notificationService.NotifyMessageAsync(receiverId, sender.Username, senderId, preview);

        return await BuildMessageDto(message);
    }

    public async Task MarkMessageDeliveredAsync(string messageId)
    {
        var message = await _unitOfWork.Messages.GetByIdAsync(messageId);
        if (message == null || message.IsDelivered)
            return;

        message.IsDelivered = true;
        message.DeliveredAt = DateTime.UtcNow;
        _unitOfWork.Messages.Update(message);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<MessageResponseDto>> GetMessagesAsync(string conversationId, string currentUserId, int page, int pageSize)
    {
        var conversation = await _unitOfWork.Conversations.GetByIdAsync(conversationId);
        if (conversation == null)
            throw new NotFoundException("Conversation", conversationId);

        if (conversation.UserOneId != currentUserId && conversation.UserTwoId != currentUserId)
            throw new UnauthorizedActionException("Bu konuşmaya erişim yetkiniz yok.");

        var messages = await _unitOfWork.Messages.GetByConversationIdAsync(conversationId, page, pageSize);
        var messageIds = messages.Select(m => m.Id).ToList();
        var hiddenMessageIds = (await _unitOfWork.MessageDeletions.FindAsync(d => d.UserId == currentUserId && messageIds.Contains(d.MessageId)))
            .Select(d => d.MessageId).ToHashSet();

        var undeliveredIncoming = messages.Where(m => m.SenderId != currentUserId && !m.IsDelivered).ToList();
        if (undeliveredIncoming.Any())
        {
            foreach (var m in undeliveredIncoming)
            {
                m.IsDelivered = true;
                m.DeliveredAt = DateTime.UtcNow;
                _unitOfWork.Messages.Update(m);
            }
            await _unitOfWork.SaveChangesAsync();
        }

        var result = new List<MessageResponseDto>();

        foreach (var m in messages)
        {
            if (hiddenMessageIds.Contains(m.Id)) continue;
            result.Add(await BuildMessageDto(m));
        }

        return result;
    }

    public async Task<IEnumerable<ConversationResponseDto>> GetMyConversationsAsync(string userId)
    {
        var conversations = await _unitOfWork.Conversations.GetUserConversationsAsync(userId);

        var myPinned = (await _unitOfWork.PinnedConversations.FindAsync(p => p.UserId == userId))
            .ToDictionary(p => p.ConversationId, p => p.PinnedAt);

        var result = new List<ConversationResponseDto>();
        foreach (var conv in conversations)
        {
            bool isPendingForMe = !conv.IsAccepted && conv.InitiatorId != null && conv.InitiatorId != userId;
            if (isPendingForMe)
                continue;

            var otherUser = conv.UserOneId == userId ? conv.UserTwo : conv.UserOne;
            var unreadCount = await _unitOfWork.Messages.GetUnreadCountAsync(conv.Id, userId);
            var isBlocked = await _blockService.IsBlockedAsync(userId, otherUser.Id);
            var isPinned = myPinned.ContainsKey(conv.Id);

            var lastMessage = conv.Messages
            .OrderByDescending(m => m.CreatedAt)
            .FirstOrDefault();

            result.Add(new ConversationResponseDto
            {
                Id = conv.Id,
                OtherUserId = otherUser.Id,
                OtherUsername = otherUser.Username,
                OtherUserProfilePhotoUrl = otherUser.ProfilePhotoUrl,
                LastMessageContent = lastMessage?.Content,
                LastMessageAt = conv.LastMessageAt,
                UnreadCount = unreadCount,
                IsAccepted = conv.IsAccepted,
                IsPendingSentByMe = !conv.IsAccepted && conv.InitiatorId == userId,
                IsBlocked = isBlocked,
                IsPinned = isPinned
            });
        }

        return result
        .OrderByDescending(c => c.IsPinned)
        .ThenByDescending(c => myPinned.ContainsKey(c.Id) ? myPinned[c.Id] : DateTime.MinValue)
        .ThenByDescending(c => c.LastMessageAt ?? DateTime.MinValue)
        .ToList();
    }

    public async Task PinConversationAsync(string userId, string conversationId)
    {
        var conversation = await _unitOfWork.Conversations.GetByIdAsync(conversationId);
        if (conversation == null)
            throw new NotFoundException("Conversation", conversationId);

        if (conversation.UserOneId != userId && conversation.UserTwoId != userId)
            throw new UnauthorizedActionException("Bu konuşmaya erişim yetkiniz yok.");

        var alreadyPinned = await _unitOfWork.PinnedConversations.AnyAsync(p => p.UserId == userId && p.ConversationId == conversationId);
        if (alreadyPinned)
            return;

        var pin = new PinnedConversation
        {
            UserId = userId,
            ConversationId = conversationId
        };
        await _unitOfWork.PinnedConversations.AddAsync(pin);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UnpinConversationAsync(string userId, string conversationId)
    {
        var pin = await _unitOfWork.PinnedConversations.FirstOrDefaultAsync(p => p.UserId == userId && p.ConversationId == conversationId);
        if (pin == null)
            return;

        _unitOfWork.PinnedConversations.Delete(pin);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<ConversationResponseDto>> GetMessageRequestsAsync(string userId)
    {
        var conversations = await _unitOfWork.Conversations.GetUserConversationsAsync(userId);

        var result = new List<ConversationResponseDto>();
        foreach (var conv in conversations)
        {
            bool isPendingForMe = !conv.IsAccepted && conv.InitiatorId != null && conv.InitiatorId != userId;
            if (!isPendingForMe)
                continue;

            var otherUser = conv.UserOneId == userId ? conv.UserTwo : conv.UserOne;

            var isBlocked = await _blockService.IsBlockedAsync(userId, otherUser.Id);
            if (isBlocked)
                continue;

            var lastMessage = conv.Messages
            .OrderByDescending(m => m.CreatedAt)
            .FirstOrDefault();

            result.Add(new ConversationResponseDto
            {
                Id = conv.Id,
                OtherUserId = otherUser.Id,
                OtherUsername = otherUser.Username,
                OtherUserProfilePhotoUrl = otherUser.ProfilePhotoUrl,
                LastMessageContent = lastMessage?.Content,
                LastMessageAt = conv.LastMessageAt,
                UnreadCount = 0,
                IsAccepted = false,
                IsPendingSentByMe = false
            });
        }

        return result;
    }

    public async Task AcceptMessageRequestAsync(string conversationId, string userId)
    {
        var conversation = await _unitOfWork.Conversations.GetByIdAsync(conversationId);
        if (conversation == null)
            throw new NotFoundException("Conversation", conversationId);

        if (conversation.UserOneId != userId && conversation.UserTwoId != userId)
            throw new UnauthorizedActionException("Bu konuşmaya erişim yetkiniz yok.");

        if (conversation.InitiatorId == userId)
            throw new ValidationException("Kendi gönderdiğiniz isteği kabul edemezsiniz.");

        conversation.IsAccepted = true;
        _unitOfWork.Conversations.Update(conversation);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task MarkAsReadAsync(string conversationId, string userId)
    {
        var conversation = await _unitOfWork.Conversations.GetByIdAsync(conversationId);
        if (conversation == null)
            throw new NotFoundException("Conversation", conversationId);

        if (conversation.UserOneId != userId && conversation.UserTwoId != userId)
            throw new UnauthorizedActionException("Bu konuşmaya erişim yetkiniz yok.");

        await _unitOfWork.Messages.MarkAsReadAsync(conversationId, userId);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<MessageResponseDto> ReactToMessageAsync(string messageId, string userId, string emoji)
    {
        if (string.IsNullOrWhiteSpace(emoji) || emoji.Length > 16)
            throw new ValidationException("Geçersiz emoji.");

        var message = await _unitOfWork.Messages.GetByIdAsync(messageId);
        if (message == null)
            throw new NotFoundException("Message", messageId);

        await EnsureParticipantAsync(message.ConversationId, userId);

        var existing = await _unitOfWork.MessageReactions.FirstOrDefaultAsync(r => r.MessageId == messageId && r.UserId == userId);

        if (existing != null)
        {
            existing.Emoji = emoji;
            _unitOfWork.MessageReactions.Update(existing);
        }
        else
        {
            var reaction = new MessageReaction
            {
                MessageId = messageId,
                UserId = userId,
                Emoji = emoji
            };
            await _unitOfWork.MessageReactions.AddAsync(reaction);
        }

        await _unitOfWork.SaveChangesAsync();

        return await BuildMessageDto(message);
    }

    public async Task RemoveReactionAsync(string messageId, string userId)
    {
        var existing = await _unitOfWork.MessageReactions.FirstOrDefaultAsync(r => r.MessageId == messageId && r.UserId == userId);
        if (existing != null)
        {
            _unitOfWork.MessageReactions.Delete(existing);
            await _unitOfWork.SaveChangesAsync();
        }
    }

    private async Task<MessageResponseDto> BuildMessageDto(Message m)
    {
        var sender = await _unitOfWork.Users.GetByIdAsync(m.SenderId);

        string? replyContent = null;
        string? replySenderUsername = null;

        if (!string.IsNullOrEmpty(m.ReplyToMessageId))
        {
            var repliedMessage = await _unitOfWork.Messages.GetByIdAsync(m.ReplyToMessageId);
            if (repliedMessage != null)
            {
                replyContent = repliedMessage.Content;
                var repliedSender = await _unitOfWork.Users.GetByIdAsync(repliedMessage.SenderId);
                replySenderUsername = repliedSender?.Username;
            }
        }

        var messageReactions = await _unitOfWork.MessageReactions.FindAsync(r => r.MessageId == m.Id);
        var reactions = new List<ReactionDto>();
        foreach (var r in messageReactions)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(r.UserId);
            reactions.Add(new ReactionDto
            {
                UserId = r.UserId,
                Username = user?.Username ?? "?",
                Emoji = r.Emoji
            });
        }

        return new MessageResponseDto
        {
            Id = m.Id,
            ConversationId = m.ConversationId,
            SenderId = m.SenderId,
            SenderUsername = sender?.Username ?? "?",
            Content = m.IsDeletedForEveryone ? "Bu mesaj silindi" : m.Content,
            MediaUrl = m.MediaUrl,
            MediaType = m.MediaType,
            IsRead = m.IsRead,
            IsDelivered = m.IsDelivered,
            ReadAt = m.ReadAt,
            CreatedAt = m.CreatedAt,
            ReplyToMessageId = m.ReplyToMessageId,
            ReplyToContent = replyContent,
            ReplyToSenderUsername = replySenderUsername,
            Reactions = reactions
        };
    }

    public async Task DeleteMessageAsync(string messageId, string userId, bool forEveryone)
    {
        var message = await _unitOfWork.Messages.GetByIdAsync(messageId);
        if (message == null)
        {
            throw new NotFoundException("Message", messageId);
        }

        await EnsureParticipantAsync(message.ConversationId, userId);
        if (forEveryone)
        {
            if (message.SenderId != userId)
                throw new UnauthorizedActionException("Sadece kendi mesajınızı herkesten silebilirsiniz.");

            message.IsDeletedForEveryone = true;
            message.Content = null;
            message.MediaUrl = null;
            message.MediaType = null;
            _unitOfWork.Messages.Update(message);

        }
        else
        {
            var alreadyDeleted = await _unitOfWork.MessageDeletions.AnyAsync(d => d.MessageId == messageId && d.UserId == userId);

            if (!alreadyDeleted)
            {
                var deletion = new MessageDeletion { MessageId = messageId, UserId = userId };
                await _unitOfWork.MessageDeletions.AddAsync(deletion);
            }
        }
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureParticipantAsync(string conversationId, string userId)
    {
        var conversation = await _unitOfWork.Conversations.GetByIdAsync(conversationId);
        if (conversation == null || (conversation.UserOneId != userId && conversation.UserTwoId != userId))
            throw new UnauthorizedActionException("Bu mesaja erişim yetkiniz yok.");
    }
}
