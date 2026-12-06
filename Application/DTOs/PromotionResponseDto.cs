namespace FiapCloudGames.Application.DTOs;

public sealed record PromotionResponseDto(
    Guid ExternalId,
    Guid GameExternalId,
    string GameName,
    string Name,
    decimal Price,
    decimal OldPrice,
    DateTime StartDate,
    DateTime EndDate,
    bool IsActive,
    DateTimeOffset CreatedAt);
