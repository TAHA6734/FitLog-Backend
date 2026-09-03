using FitLog.Application.DTOs.Event;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

public class EventService : IEventService
{
    private readonly IUnitOfWork _unitOfWork;

    public EventService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<EventResponseDto> CreateAsync(string groupId, string userId, CreateEventDto dto)
    {
        var group = await _unitOfWork.Groups.GetByIdAsync(groupId);
        if (group == null)
            throw new NotFoundException("Group", groupId);

        await EnsureAdminAsync(groupId, userId);

        var newEvent = new Event
        {
            GroupId = groupId,
            Title = dto.Title,
            Description = dto.Description,
            Location = dto.Location,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            EventDate = dto.EventDate,
            CreatedByUserId = userId
        };

        await _unitOfWork.Events.AddAsync(newEvent);
        await _unitOfWork.SaveChangesAsync();

        var fullEvent = await _unitOfWork.Events.GetWithParticipantsAsync(newEvent.Id);
        return MapToDto(fullEvent!, userId);
    }

    public async Task<EventResponseDto> GetByIdAsync(string eventId, string requestingUserId)
    {
        var ev = await _unitOfWork.Events.GetWithParticipantsAsync(eventId);
        if (ev == null)
            throw new NotFoundException("Event", eventId);

        await EnsureMemberAsync(ev.GroupId, requestingUserId);

        return MapToDto(ev, requestingUserId);
    }

    public async Task<IEnumerable<EventResponseDto>> GetByGroupIdAsync(string groupId, string requestingUserId)
    {
        await EnsureMemberAsync(groupId, requestingUserId);

        var events = await _unitOfWork.Events.GetByGroupIdAsync(groupId);

        var result = new List<EventResponseDto>();
        foreach (var ev in events)
        {
            var fullEvent = await _unitOfWork.Events.GetWithParticipantsAsync(ev.Id);
            if (fullEvent != null)
                result.Add(MapToDto(fullEvent, requestingUserId));
        }

        return result;
    }

    public async Task RespondAsync(string eventId, string userId, RespondToEventDto dto)
    {
        var ev = await _unitOfWork.Events.GetByIdAsync(eventId);
        if (ev == null)
            throw new NotFoundException("Event", eventId);

        await EnsureMemberAsync(ev.GroupId, userId);

        if (!Enum.TryParse<EventParticipationStatus>(dto.Status, true, out var status))
            throw new ValidationException("Geçersiz katılım durumu.");

        var participants = await _unitOfWork.EventParticipants.GetAllAsync();
        var existing = participants.FirstOrDefault(p => p.EventId == eventId && p.UserId == userId);

        if (existing != null)
        {
            existing.Status = status;
            existing.RespondedAt = DateTime.UtcNow;
        }
        else
        {
            await _unitOfWork.EventParticipants.AddAsync(new EventParticipant
            {
                EventId = eventId,
                UserId = userId,
                Status = status
            });
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(string eventId, string userId)
    {
        var ev = await _unitOfWork.Events.GetByIdAsync(eventId);
        if (ev == null)
            throw new NotFoundException("Event", eventId);

        // Etkinliği oluşturan kişi ya da grup admini silebilir
        if (ev.CreatedByUserId != userId)
            await EnsureAdminAsync(ev.GroupId, userId);

        _unitOfWork.Events.Delete(ev);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureAdminAsync(string groupId, string userId)
    {
        var members = await _unitOfWork.GroupMembers.GetAllAsync();
        var membership = members.FirstOrDefault(m => m.GroupId == groupId && m.UserId == userId);

        if (membership == null || membership.Role != GroupRole.Admin)
            throw new UnauthorizedActionException("Bu işlemi sadece grup admini yapabilir.");
    }

    private async Task EnsureMemberAsync(string groupId, string userId)
    {
        var isMember = await _unitOfWork.Groups.IsMemberAsync(groupId, userId);
        if (!isMember)
            throw new UnauthorizedActionException("Bu gruba üye değilsiniz.");
    }

    private static EventResponseDto MapToDto(Event ev, string requestingUserId)
    {
        var myParticipation = ev.Participants.FirstOrDefault(p => p.UserId == requestingUserId);

        return new EventResponseDto
        {
            Id = ev.Id,
            GroupId = ev.GroupId,
            Title = ev.Title,
            Description = ev.Description,
            Location = ev.Location,
            Latitude = ev.Latitude,
            Longitude = ev.Longitude,
            EventDate = ev.EventDate,
            CreatedByUserId = ev.CreatedByUserId,
            CreatedByUsername = ev.CreatedBy.Username,
            CreatedAt = ev.CreatedAt,
            GoingCount = ev.Participants.Count(p => p.Status == EventParticipationStatus.Going),
            NotGoingCount = ev.Participants.Count(p => p.Status == EventParticipationStatus.NotGoing),
            MyStatus = myParticipation?.Status.ToString(),
            Participants = ev.Participants.Select(p => new EventParticipantDto
            {
                UserId = p.UserId,
                Username = p.User.Username,
                ProfilePhotoUrl = p.User.ProfilePhotoUrl,
                Status = p.Status.ToString(),
                RespondedAt = p.RespondedAt
            }).ToList()
        };
    }
}




