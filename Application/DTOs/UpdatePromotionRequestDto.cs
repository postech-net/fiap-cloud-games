namespace FiapCloudGames.Application.DTOs;

public sealed record UpdatePromotionRequestDto(
    string Name,
    decimal Price,
    DateTime StartDate,
    DateTime EndDate,
    bool IsActive);
