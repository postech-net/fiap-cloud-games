using FiapCloudGames.Domain.Common;

namespace FiapCloudGames.Domain.Entities;

public class Game : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime LaunchAt { get; set; }
    public int MinAge { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public ICollection<Promotion> Promotions { get; set; } = [];
    public ICollection<Purchase> Purchases { get; set; } = [];
}
