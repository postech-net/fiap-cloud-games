using FiapCloudGames.Domain.Common;
using System.Diagnostics.CodeAnalysis;

namespace FiapCloudGames.Domain.Entities;

public class Game : AuditableEntity
{
    public const int MaxNameLength = 150;

    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public DateTime LaunchAt { get; private set; }
    public int MinAge { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public ICollection<Promotion> Promotions { get; private set; } = [];
    public ICollection<Purchase> Purchases { get; private set; } = [];

    [SetsRequiredMembers]
    private Game()
    {
        CreatedByUser = null!;
        UpdateByUser = null!;
    }

    [SetsRequiredMembers]
    private Game(string name, decimal price, DateTime launchAt, int minAge)
    {
        CreatedByUser = null!;
        UpdateByUser = null!;

        SetName(name);
        SetPrice(price);
        SetLaunchAt(launchAt);
        SetMinAge(minAge);
    }

    public void Update(string name, decimal price, DateTime launchAt, int minAge)
    {
        SetName(name);
        SetPrice(price);
        SetLaunchAt(launchAt);
        SetMinAge(minAge);
    }

    public static Game Create(
        string name,
        decimal price,
        DateTime launchAt,
        int minAge) =>
        new(name, price, launchAt, minAge);

    private void SetName(string name)
    {
        var trimmed = (name ?? string.Empty).Trim();

        if (trimmed.Length == 0)
            throw new ArgumentException("Nome do jogo é obrigatório.", nameof(name));

        if (trimmed.Length > MaxNameLength)
            throw new ArgumentException($"Nome deve ter no máximo {MaxNameLength} caracteres.", nameof(name));

        Name = trimmed;
    }

    private void SetPrice(decimal price)
    {
        if (price < 0)
            throw new ArgumentException("Preço não pode ser negativo.", nameof(price));

        Price = price;
    }

    private void SetLaunchAt(DateTime launchAt)
    {
        if (launchAt == default)
            throw new ArgumentException("Data de lançamento é obrigatória.", nameof(launchAt));

        LaunchAt = launchAt;
    }

    private void SetMinAge(int minAge)
    {
        if (minAge < 0)
            throw new ArgumentException("Idade mínima não pode ser negativa.", nameof(minAge));

        MinAge = minAge;
    }
}