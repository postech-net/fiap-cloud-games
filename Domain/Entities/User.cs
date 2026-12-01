using FiapCloudGames.Domain.Common;
using FiapCloudGames.Domain.Enums;

namespace FiapCloudGames.Domain.Entities;

public class User : AuditableEntity
{
    public const int MaxNameLength = 150;
    public const int MaxEmailLength = 255;
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateOnly BirthDate { get; private set; }
    public bool IsBlocked { get; private set; }
    public UserRoles Role { get; private set; }
    public ICollection<Purchase> Purchases { get; private set; } = [];

    private User() { }

    private User(string name, string email, string passwordHash, DateOnly birthDate, UserRoles role)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTimeOffset.UtcNow;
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

    public void UpdateProfile(string name, string email, DateOnly birthDate)
    {
        SetName(name);
        SetEmail(email);
        SetBirthDate(birthDate);
    }

    public void ChangePassword(string passwordHash) => SetPasswordHash(passwordHash);

    public void Block() => IsBlocked = true;

    public void Unblock() => IsBlocked = false;

    public void ChangeRole(UserRoles role) => Role = role;

    private void SetEmail(string email)
    {
        var normalizedEmail = (email ?? string.Empty).Trim().ToLowerInvariant();
        if (normalizedEmail.Length == 0)
            throw new ArgumentException("E-mail é obrigatório.", nameof(email));
        if (normalizedEmail.Length > MaxEmailLength)
            throw new ArgumentException($"E-mail deve ter no máximo {MaxEmailLength} caracteres.", nameof(email));
        if (!normalizedEmail.Contains('@'))
            throw new ArgumentException("E-mail inválido.", nameof(email));

        Email = normalizedEmail;
    }

    private void SetName(string name)
    {
        var trimmed = (name ?? string.Empty).Trim();
        if (trimmed.Length == 0)
            throw new ArgumentException("Nome é obrigatório.", nameof(name));
        if (trimmed.Length > MaxNameLength)
            throw new ArgumentException($"Nome deve ter no máximo {MaxNameLength} caracteres.", nameof(name));

        Name = trimmed;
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
