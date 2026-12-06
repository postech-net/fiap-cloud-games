using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Domain.Entities;

namespace FiapCloudGames.Application.Mappings;

public static class PromotionMapping
{
    public static PromotionResponseDto ToResponse(this Promotion promotion) => new(
        promotion.ExternalId,
        promotion.Game.ExternalId,
        promotion.Game.Name,
        promotion.Name,
        promotion.Price,
        promotion.OldPrice,
        promotion.StartDate,
        promotion.EndDate,
        promotion.IsActive,
        promotion.CreatedAt);
}
