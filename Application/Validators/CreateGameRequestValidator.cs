using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Domain.Entities;
using FluentValidation;

namespace FiapCloudGames.Application.Validators;

public sealed class CreateGameRequestValidator : AbstractValidator<CreateGameRequestDTO>
{
    public CreateGameRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Nome do jogo é obrigatório.")
            .MaximumLength(Game.MaxNameLength)
            .WithMessage($"Nome deve ter no máximo {Game.MaxNameLength} caracteres.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Preço não pode ser negativo.");

        RuleFor(x => x.LaunchAt)
            .NotEmpty()
            .WithMessage("Data de lançamento é obrigatória.");

        RuleFor(x => x.MinAge)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Idade mínima não pode ser negativa.");
    }
}
