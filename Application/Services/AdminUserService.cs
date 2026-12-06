using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Application.Mappings;
using FiapCloudGames.Application.Results;
using FiapCloudGames.Domain.Enums;
using FiapCloudGames.Domain.Entities;
using FiapCloudGames.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using FiapCloudGames.Infrastructure.Data.Interfaces;

namespace FiapCloudGames.Application.Services;

public sealed class AdminUserService(
    IUserRepository userRepository,
    IDbRepository dbRepository,
    ILogger<AdminUserService> logger) : IAdminUserService
{
    public async Task<Result<IReadOnlyList<UserResponseDto>>> GetAllUsersAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        logger.LogInformation("Usuários administrativos consultados com sucesso. Quantidade: {Count}", users.Count);
        return Result<IReadOnlyList<UserResponseDto>>.Success(
            users.Select(user => user.ToResponse()).ToList());
    }

    public async Task<Result<UserResponseDto>> GetByIdAsync(
        Guid externalId,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByExternalIdAsync(externalId, cancellationToken);
        if (user is null)
            throw LogUserNotFound(externalId);

        return Result<UserResponseDto>.Success(user.ToResponse());
    }

    public Task<Result<UserResponseDto>> BlockAsync(
        Guid externalId,
        CancellationToken cancellationToken = default) =>
        ChangeStatusAsync(externalId, block: true, cancellationToken);

    public Task<Result<UserResponseDto>> UnblockAsync(
        Guid externalId,
        CancellationToken cancellationToken = default) =>
        ChangeStatusAsync(externalId, block: false, cancellationToken);

    public async Task<Result<UserResponseDto>> ChangeRoleAsync(
        Guid externalId,
        UserRoles role,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByExternalIdAsync(externalId, cancellationToken);
        if (user is null)
            throw LogUserNotFound(externalId);

        user.ChangeRole(role);
        await dbRepository.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Role do usuário alterada com sucesso: {UserId}. Nova role: {Role}", externalId, role);
        return Result<UserResponseDto>.Success(user.ToResponse());
    }

    private async Task<Result<UserResponseDto>> ChangeStatusAsync(
        Guid externalId,
        bool block,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByExternalIdAsync(externalId, cancellationToken);
        if (user is null)
            throw LogUserNotFound(externalId);

        if (block)
            user.Block();
        else
            user.Unblock();

        await dbRepository.SaveChangesAsync(cancellationToken);
        logger.LogInformation(
            "Usuário {UserId} {Action} com sucesso.",
            externalId,
            block ? "bloqueado" : "desbloqueado");
        return Result<UserResponseDto>.Success(user.ToResponse());
    }

    private NotFoundException LogUserNotFound(Guid externalId)
    {
        logger.LogWarning("Falha na operação administrativa: usuário não encontrado. {UserId}", externalId);
        return new NotFoundException(nameof(User));
    }
}