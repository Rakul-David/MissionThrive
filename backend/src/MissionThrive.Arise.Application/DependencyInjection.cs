using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MissionThrive.Arise.Application.Interfaces;
using MissionThrive.Arise.Application.Services;

namespace MissionThrive.Arise.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => { }, typeof(DependencyInjection).Assembly);
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
