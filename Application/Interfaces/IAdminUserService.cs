using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Results;
using FiapCloudGames.Domain.Enums;

namespace FiapCloudGames.Application.Interfaces;

public interface IAdminUserService
{
    Task<Result<IReadOnlyList<UserResponseDto>>> GetAllUsersAsync(CancellationToken cancellationToken = default);
    Task<Result<UserResponseDto>> GetByIdAsync(Guid externalId, CancellationToken cancellationToken = default);
    Task<Result<UserResponseDto>> BlockAsync(Guid externalId, CancellationToken cancellationToken = default);
    Task<Result<UserResponseDto>> UnblockAsync(Guid externalId, CancellationToken cancellationToken = default);
    Task<Result<UserResponseDto>> ChangeRoleAsync(Guid externalId, UserRoles role, CancellationToken cancellationToken = default);
}
