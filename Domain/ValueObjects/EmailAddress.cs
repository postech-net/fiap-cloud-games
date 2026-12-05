using System.Text.RegularExpressions;

namespace FiapCloudGames.Domain.ValueObjects;

public sealed partial record EmailAddress
{
    private EmailAddress(string value) => Value = value;

    public string Value { get; }

    public static EmailAddress Create(string? value)
    {
        var normalizedValue = value?.Trim().ToLowerInvariant();

        if (!IsValid(normalizedValue))
            throw new ArgumentException("E-mail inválido.", nameof(value));

        return new EmailAddress(normalizedValue!);
    }

    public static bool IsValid(string? value)
    {
        var normalizedValue = value?.Trim();
        return !string.IsNullOrWhiteSpace(normalizedValue)
            && normalizedValue.Length <= 255
            && EmailFormat().IsMatch(normalizedValue);
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
    private static partial Regex EmailFormat();

    public override string ToString() => Value;
}
