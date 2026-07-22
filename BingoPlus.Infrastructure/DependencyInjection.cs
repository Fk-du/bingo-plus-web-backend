using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Infrastructure.Database;
using BingoPlus.Infrastructure.Interceptors;
using BingoPlus.Infrastructure.Repository;
using BingoPlus.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BingoPlus.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<AuditInterceptor>();

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.AddInterceptors(sp.GetRequiredService<AuditInterceptor>());
            options.UseNpgsql(configuration.GetConnectionString("connection"));
        });

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        var jwtSection = configuration.GetSection("Jwt");
        var key = jwtSection["Key"] ?? "dev-secret-key-change-in-production-min-32-chars!";
        var issuer = jwtSection["Issuer"] ?? "BingoPlus";
        var audience = jwtSection["Audience"] ?? "BingoPlus";
        var expiryMinutes = int.TryParse(jwtSection["ExpiryMinutes"], out var m) ? m : 60;

        services.AddSingleton<ITokenService>(new TokenService(key, issuer, audience, expiryMinutes));

        return services;
    }
}
