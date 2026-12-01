using FiapCloudGames.Domain.Common;

namespace FiapCloudGames.Domain.Entities;

public class Promotion : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal OldPrice { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public long GameId { get; set; }
    public Game Game { get; set; } = null!;
    public ICollection<Purchase> Purchases { get; set; } = [];
}
