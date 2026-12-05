using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.DTOs.Auth;
using FiapCloudGames.Application.Results;

namespace FiapCloudGames.Application.Interfaces;

public interface IUserService
{
    Task<Result<UserResponseDto>> CreateAsync(UserRequestDto request, CancellationToken cancellationToken = default);
    Task<Result<UserResponseDto>> UpdateAsync(Guid externalId, UserUpdateRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<UserResponseDto>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<UserResponseDto>> GetByIdAsync(Guid externalId, CancellationToken cancellationToken = default);
    Task<Result<TokenResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
