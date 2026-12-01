using FiapCloudGames.Domain.Common;

namespace FiapCloudGames.Domain.Entities;

public class Game : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public DateTime LaunchAt { get; private set; }
    public int MinAge { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public ICollection<Promotion> Promotions { get; private set; } = [];
    public ICollection<Purchase> Purchases { get; private set; } = [];

    private Game() { }

    private Game(string name, decimal price, DateTime launchAt, int minAge)
    {
        Id = Guid.NewGuid();
        Update(name, price, launchAt, minAge);
    }

    public static Game Create(string name, decimal price, DateTime launchAt, int minAge) =>
        new(name, price, launchAt, minAge);

    public void Update(string name, decimal price, DateTime launchAt, int minAge)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nome é obrigatório.", nameof(name));
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price));
        if (minAge < 0)
            throw new ArgumentOutOfRangeException(nameof(minAge));

        Name = name.Trim();
        Price = price;
        LaunchAt = launchAt;
        MinAge = minAge;
    }

    public void Delete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }

    public void Restore()
    {
        IsDeleted = false;
        DeletedAt = null;
    }
}
