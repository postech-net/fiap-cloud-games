using FiapCloudGames.Domain.Enums;

namespace FiapCloudGames.Application.DTOs;

public sealed record UserResponseDto(
    long Id,
    string Name,
    string Email,
    DateOnly BirthDate,
    bool IsBlocked,
    UserRoles Role,
    DateTimeOffset CreatedAt);
