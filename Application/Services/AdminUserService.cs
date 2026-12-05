using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Application.Mappings;
using FiapCloudGames.Application.Results;
using FiapCloudGames.Domain.Enums;

namespace FiapCloudGames.Application.Services;

public sealed class AdminUserService(IUserRepository userRepository) : IAdminUserService
{
    public async Task<Result<IReadOnlyList<UserResponseDto>>> GetAllUsersAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        return Result<IReadOnlyList<UserResponseDto>>.Success(
            users.Select(user => user.ToResponse()).ToList());
    }

    public async Task<Result<UserResponseDto>> GetByIdAsync(
        Guid externalId,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByExternalIdAsync(externalId, cancellationToken);
        return user is null
            ? Result<UserResponseDto>.Failure("not_found", "Usuário não encontrado.")
            : Result<UserResponseDto>.Success(user.ToResponse());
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
            return Result<UserResponseDto>.Failure("not_found", "Usuário não encontrado.");

        user.ChangeRole(role);
        await userRepository.SaveChangesAsync(cancellationToken);
        return Result<UserResponseDto>.Success(user.ToResponse());
    }

    private async Task<Result<UserResponseDto>> ChangeStatusAsync(
        Guid externalId,
        bool block,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByExternalIdAsync(externalId, cancellationToken);
        if (user is null)
            return Result<UserResponseDto>.Failure("not_found", "Usuário não encontrado.");

        if (block)
            user.Block();
        else
            user.Unblock();

        await userRepository.SaveChangesAsync(cancellationToken);
        return Result<UserResponseDto>.Success(user.ToResponse());
    }
}