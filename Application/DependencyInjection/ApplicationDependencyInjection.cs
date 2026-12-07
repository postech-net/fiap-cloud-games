using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Application.Services;
using FiapCloudGames.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace FiapCloudGames.Application.DependencyInjection;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplicationDependencyInjection(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAdminUserService, AdminUserService>();
        services.AddScoped<IValidator<CreateUserRequestDto>, CreateUserRequestValidator>();
        services.AddScoped<IValidator<UpdateUserRequestDto>, UpdateUserRequestValidator>();
        services.AddScoped<IValidator<CreateGameRequestDto>, CreateGameRequestValidator>();
        services.AddScoped<IValidator<UpdateGameRequestDto>, UpdateGameRequestValidator>();
        services.AddScoped<IValidator<CreatePromotionRequestDto>, CreatePromotionRequestValidator>();
        services.AddScoped<IValidator<UpdatePromotionRequestDto>, UpdatePromotionRequestValidator>();
        services.AddScoped<IGameService, GameService>();
        services.AddScoped<IPurchaseService, PurchaseService>();
        services.AddScoped<IPromotionService, PromotionService>();

        return services;
    }
}
