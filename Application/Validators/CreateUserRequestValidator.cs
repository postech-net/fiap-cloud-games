using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Domain.Rules;
using FiapCloudGames.Domain.ValueObjects;
using FluentValidation;

namespace FiapCloudGames.Application.Validators;

public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequestDto>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Nome é obrigatório.")
            .MaximumLength(150)
            .WithMessage("Nome deve ter no máximo 150 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("E-mail é obrigatório.")
            .Must(EmailAddress.IsValid)
            .WithMessage("E-mail inválido.");

        RuleFor(x => x.Password)
            .Custom((password, context) =>
            {
                foreach (var error in PasswordPolicy.Validate(password))
                    context.AddFailure(nameof(CreateUserRequestDto.Password), error);
            });

        RuleFor(x => x.BirthDate)
            .NotEmpty()
            .WithMessage("Data de nascimento é obrigatória.")
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Data de nascimento não pode estar no futuro.");
    }
}
