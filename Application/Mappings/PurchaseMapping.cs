using FiapCloudGames.Domain.Entities;

namespace FiapCloudGames.Application.Mappings;

public static class PurchaseMapping
{
    public static DTOs.PurchaseResponseDto ToResponse(this Purchase purchase) =>
        new(
            purchase.ExternalId,
            purchase.Game.ExternalId,
            purchase.Game.Name,
            purchase.Price,
            purchase.Game.Price,
            purchase.Promotion?.ExternalId,
            purchase.PurchasedAt,
            purchase.CreatedByUserId);
}
