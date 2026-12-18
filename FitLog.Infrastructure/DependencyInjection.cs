using FitLog.Infrastructure.FileStorage;
using FitLog.Application.Interfaces;
using FitLog.Domain.Interfaces;
using FitLog.Infrastructure.Persistence;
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
        // Bağlantı cümlesi koda/repoya yazılmaz: appsettings.Development.json (git'e girmez),
        // dotnet user-secrets ya da ConnectionStrings__DefaultConnection ortam değişkeninden okunur.
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection ayarı bulunamadı. appsettings.Development.json, user-secrets veya ortam değişkeni ile tanımlayın.");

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
