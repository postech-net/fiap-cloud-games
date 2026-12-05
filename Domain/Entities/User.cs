using FiapCloudGames.Domain.Common;
using FiapCloudGames.Domain.Enums;
using FiapCloudGames.Domain.ValueObjects;
using System.Diagnostics.CodeAnalysis;

namespace FiapCloudGames.Domain.Entities;

public class User : AuditableEntity
{
    public const int MaxNameLength = 150;
    public const int MaxEmailLength = 255;
    public string Name { get; private set; } = string.Empty;
    public EmailAddress Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateOnly BirthDate { get; private set; }
    public bool IsBlocked { get; private set; }
    public UserRoles Role { get; private set; }
    public ICollection<Purchase> CreatedPurchases { get; private set; } = [];
    public ICollection<Promotion> CreatedPromotions { get; private set; } = [];
    public ICollection<Game> CreatedGames { get; private set; } = [];

    private User()
    {
    }

    [SetsRequiredMembers]
    private User(string name, string email, string passwordHash, DateOnly birthDate, UserRoles role)
    {
        SetName(name);
        SetEmail(email);
        SetPasswordHash(passwordHash);
        SetBirthDate(birthDate);
        Role = role;
    }

    public static User Create(
        string name,
        string email,
        string passwordHash,
        DateOnly birthDate,
        UserRoles role = UserRoles.User) =>
        new(name, email, passwordHash, birthDate, role);

    public void Update(string name, string passwordHash)
    {
        SetName(name);
        SetPasswordHash(passwordHash);
    }

    public void Block() => IsBlocked = true;

    public void Unblock() => IsBlocked = false;

    public void ChangeRole(UserRoles role) => Role = role;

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

    private void SetEmail(string email)
    {
        Email = EmailAddress.Create(email);
    }

    private void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Hash da senha é obrigatório.", nameof(passwordHash));

        PasswordHash = passwordHash;
    }

    private void SetBirthDate(DateOnly birthDate)
    {
        if (birthDate > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new ArgumentException("Data de nascimento não pode estar no futuro.", nameof(birthDate));

        BirthDate = birthDate;
    }
}
