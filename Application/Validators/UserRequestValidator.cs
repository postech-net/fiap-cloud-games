using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Domain.Rules;
using FiapCloudGames.Domain.ValueObjects;
using FluentValidation;

namespace FiapCloudGames.Application.Validators;

public class UserRequestValidator : AbstractValidator<UserRequestDto>
{
    public UserRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("E-mail é obrigatório.")
            .Must(EmailAddress.IsValid)
            .WithMessage("E-mail inválido.");

        RuleFor(x => x.Password)
            .Custom((password, context) =>
            {
                foreach (var error in PasswordPolicy.Validate(password))
                    context.AddFailure(nameof(UserRequestDto.Password), error);
            });
    }
}
