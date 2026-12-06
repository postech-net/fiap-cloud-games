namespace FiapCloudGames.Application.DTOs;

public sealed record PurchaseResponseDto(
    Guid ExternalId,
    Guid GameExternalId,
    string GameName,
    decimal Price,
    decimal OriginalPrice,
    Guid? PromotionExternalId,
    DateTime PurchasedAt,
    long? UserId);
