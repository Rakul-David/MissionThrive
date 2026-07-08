using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MissionThrive.Arise.Application.Interfaces;
using MissionThrive.Arise.Infrastructure.Persistence;
using MissionThrive.Arise.Infrastructure.Repositories;
using MissionThrive.Arise.Infrastructure.Security;

namespace MissionThrive.Arise.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AriseDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions => sqlOptions.MigrationsAssembly(typeof(AriseDbContext).Assembly.FullName)));

        services.AddScoped<IRegistrationRepository, RegistrationRepository>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
