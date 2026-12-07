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
    public long GameId { get; private set; }
    public Game Game { get; private set; } = null!;
    public ICollection<Purchase> Purchases { get; private set; } = [];

    private Promotion()
    {
    }

    private Promotion(
        Game game,
        string name,
        decimal price,
        DateTime startDate,
        DateTime endDate,
        bool isActive)
    {
        Game = game;
        GameId = game.Id;
        IsDeleted = false;
        Apply(name, price, startDate, endDate, isActive);
    }

    public static Promotion Create(
        Game game,
        string name,
        decimal price,
        DateTime startDate,
        DateTime endDate,
        bool isActive)
    {
        ArgumentNullException.ThrowIfNull(game);

        if (game.IsDeleted)
            throw new ArgumentException("Não é possível criar promoção para um jogo excluído.", nameof(game));

        return new Promotion(game, name, price, startDate, endDate, isActive);
    }

    public void Update(
        string name,
        decimal price,
        DateTime startDate,
        DateTime endDate,
        bool isActive) =>
        Apply(name, price, startDate, endDate, isActive);

    public void Deactivate()
    {
        IsDeleted = true;
        IsActive = false;
    }

    private void Apply(
        string name,
        decimal price,
        DateTime startDate,
        DateTime endDate,
        bool isActive)
    {
        var trimmedName = (name ?? string.Empty).Trim();
        if (trimmedName.Length == 0)
            throw new ArgumentException("Nome da promoção é obrigatório.", nameof(name));

        if (trimmedName.Length > 150)
            throw new ArgumentException("Nome deve ter no máximo 150 caracteres.", nameof(name));

        if (price <= 0)
            throw new ArgumentException("Preço promocional deve ser maior que zero.", nameof(price));

        if (price >= Game.Price)
            throw new ArgumentException("O preço promocional deve ser menor que o preço original do jogo.", nameof(price));

        var utcStartDate = EnsureUtc(startDate);
        var utcEndDate = EnsureUtc(endDate);
        if (utcEndDate <= utcStartDate)
            throw new ArgumentException("Data final deve ser posterior à data inicial.", nameof(endDate));

        Name = trimmedName;
        Price = price;
        OldPrice = Game.Price;
        StartDate = utcStartDate;
        EndDate = utcEndDate;
        IsActive = isActive;
    }

    private static DateTime EnsureUtc(DateTime value) =>
        value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime();
}
