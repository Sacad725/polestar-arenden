using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PolestarArenden.Application.Auth;
using PolestarArenden.Application.Cases;
using PolestarArenden.Application.Common;
using PolestarArenden.Application.Stats;
using PolestarArenden.Infrastructure.Auth;
using PolestarArenden.Infrastructure.Data;

namespace PolestarArenden.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var provider = config["Database:Provider"] ?? "Sqlite";
        var connectionString = config.GetConnectionString("Default") ?? "Data Source=polestar.db";

        // I drift (Render) finns DATABASE_URL. Då används Postgres.
        var databaseUrl = config["DATABASE_URL"];
        if (!string.IsNullOrWhiteSpace(databaseUrl))
        {
            provider = "Postgres";
            connectionString = DatabaseUrl.ToNpgsql(databaseUrl);
        }

        if (provider == "Postgres")
        {
            services.AddDbContext<AppDbContext, PostgresAppDbContext>(o => o.UseNpgsql(connectionString));
        }
        else
        {
            services.AddDbContext<AppDbContext, SqliteAppDbContext>(o => o.UseSqlite(connectionString));
        }

        services.Configure<JwtOptions>(config.GetSection("Jwt"));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddSingleton<ITokenService, JwtTokenService>();
        services.AddScoped<AuthService>();
        services.AddScoped<ICaseRepository, CaseRepository>();
        services.AddScoped<CaseService>();
        services.AddScoped<StatsService>();
        services.AddSingleton<IClock, SystemClock>();

        return services;
    }
}
