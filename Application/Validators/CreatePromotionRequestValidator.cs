using FiapCloudGames.Application.DTOs;
using FluentValidation;

namespace FiapCloudGames.Application.Validators;

public sealed class CreatePromotionRequestValidator : AbstractValidator<CreatePromotionRequestDto>
{
    public CreatePromotionRequestValidator()
    {
        RuleFor(x => x.GameId)
            .NotEmpty().WithMessage("O jogo da promoção é obrigatório.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome da promoção é obrigatório.")
            .MaximumLength(150).WithMessage("Nome deve ter no máximo 150 caracteres.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Preço promocional deve ser maior que zero.");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Data inicial é obrigatória.");

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate)
            .WithMessage("Data final deve ser posterior à data inicial.");
    }
}
