namespace FiapCloudGames.Domain.Rules;

public static class PasswordPolicy
{
    public static IReadOnlyList<string> Validate(string? password)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(password))
        {
            errors.Add("Senha é obrigatória.");
            return errors;
        }

        if (password.Length < 8)
            errors.Add("A senha deve ter no mínimo 8 caracteres.");
        if (!password.Any(char.IsLetter))
            errors.Add("A senha deve conter letras.");
        if (!password.Any(char.IsDigit))
            errors.Add("A senha deve conter números.");
        if (password.All(char.IsLetterOrDigit))
            errors.Add("A senha deve conter caracteres especiais.");

        return errors;
    }

    public static bool IsValid(string? password) => Validate(password).Count == 0;
}
