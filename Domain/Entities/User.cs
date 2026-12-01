using FiapCloudGames.Domain.Common;
using FiapCloudGames.Domain.Enums;

namespace FiapCloudGames.Domain.Entities;

public class User : AuditableEntity
{
    public const int MaxNameLength = 150;
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateOnly BirthDate { get; private set; }
    public bool IsBlocked { get; set; } = false;
    public UserRoles Role { get; set; }
    public ICollection<Purchase> CreatedPurchases { get; set; } = [];
    public ICollection<Promotion> CreatedPromotions { get; set; } = [];
    public ICollection<Game> CreatedGames { get; set; } = [];

    private User() { }

    public void Update(string name) => SetName(name);

    public void Blocked() => IsBlocked = true;

    public static string Normalize(string? name) => (name ?? string.Empty).Trim().ToUpperInvariant();

    private void SetName(string name)
    {
        var trimmed = (name ?? string.Empty).Trim();
        if (trimmed.Length == 0)
            throw new ArgumentException("Nome é obrigatório.", nameof(name));
        if (trimmed.Length > MaxNameLength)
            throw new ArgumentException($"Nome deve ter no máximo {MaxNameLength} caracteres.", nameof(name));

        Name = trimmed;
    }
}
