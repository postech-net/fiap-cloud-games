using FiapCloudGames.Domain.Common;

namespace FiapCloudGames.Domain.Entities;

public class Purchase : AuditableEntity
{
    public decimal Price { get; set; }
    public DateTime PurchasedAt { get; set; }
    public Guid GameId { get; set; }
    public Game Game { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid? PromotionId { get; set; }
    public Promotion? Promotion { get; set; }
}
