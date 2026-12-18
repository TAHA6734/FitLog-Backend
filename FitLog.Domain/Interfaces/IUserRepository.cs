using FitLog.Domain.Entities;

namespace FitLog.Domain.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByRefreshTokenAsync(string refreshToken);

        Task<bool> ExistsAsync(string username, string email);


    }
}
