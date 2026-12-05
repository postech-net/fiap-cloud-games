using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Domain.Rules;
using FluentValidation;

namespace FiapCloudGames.Application.Validators;

public sealed class UserUpdateRequestValidator : AbstractValidator<UserUpdateRequest>
{
    public UserUpdateRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Nome é obrigatório.")
            .MaximumLength(150)
            .WithMessage("Nome deve ter no máximo 150 caracteres.");

        RuleFor(x => x.Password)
            .Custom((password, context) =>
            {
                foreach (var error in PasswordPolicy.Validate(password))
                    context.AddFailure(nameof(UserUpdateRequest.Password), error);
            });
    }
}
