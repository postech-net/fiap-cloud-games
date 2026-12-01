using FiapCloudGames.Domain.Common;

namespace FiapCloudGames.Domain.Entities;

public class Promotion : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public decimal OldPrice { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public bool IsActive { get; private set; }
    public bool IsDeleted { get; private set; }
    public Guid GameId { get; private set; }
    public Game Game { get; private set; } = null!;
    public ICollection<Purchase> Purchases { get; private set; } = [];

    private Promotion() { }

    private Promotion(string name, decimal price, decimal oldPrice, DateTime startDate, DateTime endDate, Guid gameId)
    {
        Id = Guid.NewGuid();
        Update(name, price, oldPrice, startDate, endDate);
        GameId = gameId;
        IsActive = true;
    }

    public static Promotion Create(string name, decimal price, decimal oldPrice, DateTime startDate, DateTime endDate, Guid gameId) =>
        new(name, price, oldPrice, startDate, endDate, gameId);

    public void Update(string name, decimal price, decimal oldPrice, DateTime startDate, DateTime endDate)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nome é obrigatório.", nameof(name));
        if (price < 0 || oldPrice < 0 || price > oldPrice)
            throw new ArgumentException("Preço promocional inválido.", nameof(price));
        if (endDate <= startDate)
            throw new ArgumentException("Data final deve ser posterior à data inicial.", nameof(endDate));

        Name = name.Trim();
        Price = price;
        OldPrice = oldPrice;
        StartDate = startDate;
        EndDate = endDate;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    public void Delete() => IsDeleted = true;
}
