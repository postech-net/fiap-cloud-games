using FiapCloudGames.Application.DTOs;
using FluentValidation;

namespace FiapCloudGames.Application.Validators;

public sealed class UpdatePromotionRequestValidator : AbstractValidator<UpdatePromotionRequestDto>
{
    public UpdatePromotionRequestValidator()
    {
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
