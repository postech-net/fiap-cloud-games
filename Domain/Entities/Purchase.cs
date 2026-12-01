using FiapCloudGames.Domain.Common;

namespace FiapCloudGames.Domain.Entities;

public class Purchase : AuditableEntity
{
    public decimal Price { get; private set; }
    public DateTime PurchasedAt { get; private set; }
    public Guid GameId { get; private set; }
    public Game Game { get; private set; } = null!;
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;
    public Guid? PromotionId { get; private set; }
    public Promotion? Promotion { get; private set; }

    private Purchase() { }

    private Purchase(Guid userId, Guid gameId, decimal price, Guid? promotionId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Usuário é obrigatório.", nameof(userId));
        if (gameId == Guid.Empty)
            throw new ArgumentException("Jogo é obrigatório.", nameof(gameId));
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price));

        Id = Guid.NewGuid();
        UserId = userId;
        GameId = gameId;
        Price = price;
        PromotionId = promotionId;
        PurchasedAt = DateTime.UtcNow;
    }

    public static Purchase Create(Guid userId, Guid gameId, decimal price, Guid? promotionId = null) =>
        new(userId, gameId, price, promotionId);
}
