using FiapCloudGames.Domain.Common;

namespace FiapCloudGames.Domain.Entities;

public class Purchase : AuditableEntity
{
    public decimal Price { get; private set; }
    public DateTime PurchasedAt { get; private set; }
    public long GameId { get; private set; }
    public Game Game { get; private set; } = null!;
    public long? PromotionId { get; private set; }
    public Promotion? Promotion { get; private set; }

    private Purchase()
    {
    }

    private Purchase(
        Game game,
        Promotion? promotion,
        decimal price,
        DateTime purchasedAt,
        long userId)
    {
        if (price < 0)
            throw new ArgumentException("Preço da compra não pode ser negativo.", nameof(price));

        if (purchasedAt == default)
            throw new ArgumentException("Data da compra é obrigatória.", nameof(purchasedAt));

        if (userId <= 0)
            throw new ArgumentException("Usuário da compra é obrigatório.", nameof(userId));

        Game = game;
        GameId = game.Id;
        Promotion = promotion;
        PromotionId = promotion?.Id;
        Price = price;
        PurchasedAt = purchasedAt;
        CreatedByUserId = userId;
    }

    public static Purchase Create(
        Game game,
        Promotion? promotion,
        decimal price,
        DateTime purchasedAt,
        long userId)
    {
        ArgumentNullException.ThrowIfNull(game);
        return new Purchase(game, promotion, price, purchasedAt, userId);
    }
}
