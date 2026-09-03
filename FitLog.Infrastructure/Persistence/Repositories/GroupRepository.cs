using FitLog.Domain.Entities;
using FitLog.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitLog.Infrastructure.Persistence.Repositories;

public class GroupRepository : GenericRepository<Group>,IGroupRepository
{
    public GroupRepository(AppDbContext context) :base(context) { }
    public async Task<Group?> GetWithMembersAsync(string groupId)
    {
        return await _dbSet
            .Include(g=>g.Members)
                .ThenInclude(m=>m.User)
            .Include(g=>g.CreatedBy)
            .FirstOrDefaultAsync(g=>g.Id == groupId);
    }
    public async Task<IEnumerable<Group>> GetByUserIdAsync(string userId)
    {
        return await _context.GroupMembers
            .Where(gm=>gm.UserId == userId)
            .Select(gm=>gm.Group)
            .ToListAsync();
    }
    public async Task<bool> IsMemberAsync(string groupId,string userId)
    {
        return await _context.GroupMembers
            .AnyAsync(gm => gm.GroupId == groupId && gm.UserId == userId);
    }
}
