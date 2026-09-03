using FitLog.Infrastructure.FileStorage;
using FitLog.Application.Interfaces;
using FitLog.Domain.Interfaces;
using FitLog.Infrastructure.Persistence;
using FitLog.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FitLog.Infrastructure.Identity;
using FitLog.Infrastructure.Email;
namespace FitLog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var encryptedConnectionString = configuration.GetConnectionString("DefaultConnection");
        var connectionString = EncryptionHelper.Decrypt(encryptedConnectionString!);

        services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(connectionString));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IPasswordHasher,PasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IFileService,CloudinaryFileService>();
        services.AddScoped<IEmailService, SmtpEmailService>();

        return services;
    }
}
