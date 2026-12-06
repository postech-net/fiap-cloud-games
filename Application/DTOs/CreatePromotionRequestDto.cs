namespace FiapCloudGames.Application.DTOs;

public sealed record CreatePromotionRequestDto(
    Guid GameId,
    string Name,
    decimal Price,
    DateTime StartDate,
    DateTime EndDate,
    bool IsActive);
