using FiapCloudGames.Domain.Enums;

namespace FiapCloudGames.Application.DTOs;

public sealed record UserResponseDto(
    Guid ExternalId,
    string Name,
    string Email,
    DateOnly BirthDate,
    bool IsBlocked,
    UserRoles Role,
    DateTimeOffset CreatedAt);
