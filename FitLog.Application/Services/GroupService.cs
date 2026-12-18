using FitLog.Application.DTOs.Group;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

public class GroupService : IGroupService
{
    private readonly IUnitOfWork _unitOfWork;

    public GroupService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GroupResponseDto> CreateAsync(string userId, CreateGroupDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);

        var group = new Group
        {
            Name = dto.Name,
            Description = dto.Description,
            CreatedByUserId = userId
        };

        await _unitOfWork.Groups.AddAsync(group);
        await _unitOfWork.SaveChangesAsync();

        // Kuran kişi otomatik olarak Admin rolüyle üye olur
        var membership = new GroupMember
        {
            GroupId = group.Id,
            UserId = userId,
            Role = GroupRole.Admin
        };

        await _unitOfWork.GroupMembers.AddAsync(membership);
        await _unitOfWork.SaveChangesAsync();

        return new GroupResponseDto
        {
            Id = group.Id,
            Name = group.Name,
            Description = group.Description,
            PhotoUrl = group.PhotoUrl,
            CreatedByUserId = userId,
            CreatedByUsername = user.Username,
            MemberCount = 1,
            CreatedAt = group.CreatedAt
        };
    }

    public async Task<GroupResponseDto> GetByIdAsync(string groupId)
    {
        var group = await _unitOfWork.Groups.GetWithMembersAsync(groupId);
        if (group == null)
            throw new NotFoundException("Group", groupId);

        return new GroupResponseDto
        {
            Id = group.Id,
            Name = group.Name,
            Description = group.Description,
            PhotoUrl = group.PhotoUrl,
            CreatedByUserId = group.CreatedByUserId,
            CreatedByUsername = group.CreatedBy.Username,
            MemberCount = group.Members.Count,
            CreatedAt = group.CreatedAt
        };
    }

    public async Task<IEnumerable<GroupResponseDto>> GetMyGroupsAsync(string userId)
    {
        var groups = await _unitOfWork.Groups.GetByUserIdAsync(userId);

        var result = new List<GroupResponseDto>();
        foreach (var group in groups)
        {
            var fullGroup = await _unitOfWork.Groups.GetWithMembersAsync(group.Id);
            if (fullGroup != null)
            {
                result.Add(new GroupResponseDto
                {
                    Id = fullGroup.Id,
                    Name = fullGroup.Name,
                    Description = fullGroup.Description,
                    PhotoUrl = fullGroup.PhotoUrl,
                    CreatedByUserId = fullGroup.CreatedByUserId,
                    CreatedByUsername = fullGroup.CreatedBy.Username,
                    MemberCount = fullGroup.Members.Count,
                    CreatedAt = fullGroup.CreatedAt
                });
            }
        }

        return result;
    }

    public async Task<IEnumerable<GroupMemberDto>> GetMembersAsync(string groupId)
    {
        var group = await _unitOfWork.Groups.GetWithMembersAsync(groupId);
        if (group == null)
            throw new NotFoundException("Group", groupId);

        return group.Members.Select(m => new GroupMemberDto
        {
            UserId = m.UserId,
            Username = m.User.Username,
            ProfilePhotoUrl = m.User.ProfilePhotoUrl,
            Role = m.Role.ToString(),
            JoinedAt = m.JoinedAt
        });
    }

    public async Task JoinAsync(string groupId, string userId)
    {
        var group = await _unitOfWork.Groups.GetByIdAsync(groupId);
        if (group == null)
            throw new NotFoundException("Group", groupId);

        var alreadyMember = await _unitOfWork.Groups.IsMemberAsync(groupId, userId);
        if (alreadyMember)
            throw new ValidationException("Bu gruba zaten üyesiniz.");

        var membership = new GroupMember
        {
            GroupId = groupId,
            UserId = userId,
            Role = GroupRole.Member
        };

        await _unitOfWork.GroupMembers.AddAsync(membership);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task LeaveAsync(string groupId, string userId)
    {
        var membership = await _unitOfWork.GroupMembers.FirstOrDefaultAsync(m => m.GroupId == groupId && m.UserId == userId);
        if (membership == null)
            throw new NotFoundException("Bu grupta üyeliğiniz bulunamadı.");

        var group = await _unitOfWork.Groups.GetByIdAsync(groupId);
        if (group != null && group.CreatedByUserId == userId)
            throw new ValidationException("Grup kurucusu gruptan ayrılamaz. Grubu silebilirsiniz.");

        _unitOfWork.GroupMembers.Delete(membership);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(string groupId, string userId)
    {
        var group = await _unitOfWork.Groups.GetByIdAsync(groupId);
        if (group == null)
            throw new NotFoundException("Group", groupId);

        if (group.CreatedByUserId != userId)
            throw new UnauthorizedActionException("Bu grubu silme yetkiniz yok.");

        _unitOfWork.Groups.Delete(group);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<GroupResponseDto>> SearchGroupsAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return Enumerable.Empty<GroupResponseDto>();
        var term = query.Trim();
        var filtered = (await _unitOfWork.Groups.FindAsync(g => g.Name.Contains(term))).Take(50);

        var result = new List<GroupResponseDto>();
        foreach (var group in filtered)
        {
            var fullGroup = await _unitOfWork.Groups.GetWithMembersAsync(group.Id);
            if (fullGroup != null)
            {
                result.Add(new GroupResponseDto
                {
                    Id = fullGroup.Id,
                    Name = fullGroup.Name,
                    Description = fullGroup.Description,
                    PhotoUrl = fullGroup.PhotoUrl,
                    CreatedByUserId = fullGroup.CreatedByUserId,
                    CreatedByUsername = fullGroup.CreatedBy.Username,
                    MemberCount = fullGroup.Members.Count,
                    CreatedAt = fullGroup.CreatedAt
                }


                );
            }
        }
        return result;
    }

    public async Task KickMemberAsync(string groupId, string requesterId, string targetUserId)
    {
        var group = await _unitOfWork.Groups.GetByIdAsync(groupId);
        if (group == null)
            throw new NotFoundException("Group", groupId);

        var requesterMembership = await _unitOfWork.GroupMembers.FirstOrDefaultAsync(m => m.GroupId == groupId && m.UserId == requesterId);

        if (requesterMembership == null || requesterMembership.Role != GroupRole.Admin)
            throw new UnauthorizedActionException("Bu işlemi yapma yetkiniz yok.");

        if (targetUserId == requesterId)
            throw new ValidationException("Kendinizi bu şekilde çıkaramazsınız, 'Gruptan Ayrıl' butonunu kullanın.");

        if (targetUserId == group.CreatedByUserId)
            throw new UnauthorizedActionException("Grup kurucusu gruptan çıkarılamaz.");

        var targetMembership = await _unitOfWork.GroupMembers.FirstOrDefaultAsync(m => m.GroupId == groupId && m.UserId == targetUserId);
        if (targetMembership == null)
            throw new NotFoundException("Bu kullanıcının grup üyeliği bulunamadı.");

        _unitOfWork.GroupMembers.Delete(targetMembership);
        await _unitOfWork.SaveChangesAsync();
    }
}

