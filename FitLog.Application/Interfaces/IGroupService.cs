using FitLog.Application.DTOs.Group;

namespace FitLog.Application.Interfaces;

public interface IGroupService
{
    Task<GroupResponseDto> CreateAsync(string userId, CreateGroupDto dto);
    Task<GroupResponseDto> GetByIdAsync(string groupId);


    Task<IEnumerable<GroupResponseDto>> GetMyGroupsAsync(string userId);
    Task<IEnumerable<GroupMemberDto>> GetMembersAsync(string groupId);

    Task JoinAsync(string groupId, string userId);
    Task DeleteAsync(string groupId, string userId);
    Task LeaveAsync(string groupId, string userId);
    Task<IEnumerable<GroupResponseDto>> SearchGroupsAsync(string query);
    Task KickMemberAsync(string groupId, string requesterId, string targetUserId);

}
