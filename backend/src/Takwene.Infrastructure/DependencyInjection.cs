using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Takwene.Application.Auth;
using Takwene.Application.Common;
using Takwene.Infrastructure.Auth;
using Takwene.Infrastructure.Persistence;

namespace Takwene.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

        services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddOptions<JwtOptions>()
            .Bind(config.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<AuthUsersOptions>().Bind(config.GetSection(AuthUsersOptions.SectionName));

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IAuthService, JwtAuthService>();

        return services;
    }
}
