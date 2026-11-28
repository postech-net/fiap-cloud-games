using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FiapCloudGames.Application.DependencyInjection;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplicationDependencyInjection(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}
