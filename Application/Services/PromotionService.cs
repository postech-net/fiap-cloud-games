using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Application.Mappings;
using FiapCloudGames.Application.Results;
using FiapCloudGames.Domain.Entities;
using FiapCloudGames.Domain.Exceptions;
using FluentValidation;
using Microsoft.Extensions.Logging;
using DomainValidationException = FiapCloudGames.Domain.Exceptions.ValidationException;

namespace FiapCloudGames.Application.Services;

public sealed class PromotionService(
    IPromotionRepository promotionRepository,
    IGameRepository gameRepository,
    IDbRepository dbRepository,
    IValidator<CreatePromotionRequestDto> createValidator,
    IValidator<UpdatePromotionRequestDto> updateValidator,
    ILogger<PromotionService> logger) : IPromotionService
{
    public async Task<Result<IReadOnlyList<PromotionResponseDto>>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var promotions = await promotionRepository.GetAllAsync(cancellationToken);
        var response = promotions.Select(promotion => promotion.ToResponse()).ToList();
        return Result<IReadOnlyList<PromotionResponseDto>>.Success(response);
    }

    public async Task<Result<PromotionResponseDto>> GetByIdAsync(
        Guid externalId,
        CancellationToken cancellationToken = default)
    {
        var promotion = await promotionRepository.GetByIdAsync(externalId, cancellationToken)
            ?? throw new NotFoundException(nameof(Promotion));

        return Result<PromotionResponseDto>.Success(promotion.ToResponse());
    }

    public async Task<Result<PromotionResponseDto>> CreateAsync(
        CreatePromotionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidateAsync(createValidator, request, cancellationToken);

        var game = await gameRepository.GetByIdAsync(request.GameId, cancellationToken)
            ?? throw new NotFoundException(nameof(Game));

        var promotion = Promotion.Create(
            game,
            request.Name,
            request.Price,
            request.StartDate,
            request.EndDate,
            request.IsActive);

        await promotionRepository.AddAsync(promotion, cancellationToken);
        await dbRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Promoção criada. PromotionId: {PromotionId}, GameId: {GameId}", promotion.ExternalId, game.ExternalId);
        return Result<PromotionResponseDto>.Success(promotion.ToResponse());
    }

    public async Task<Result<PromotionResponseDto>> UpdateAsync(
        Guid externalId,
        UpdatePromotionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidateAsync(updateValidator, request, cancellationToken);

        var promotion = await promotionRepository.GetByIdAsync(externalId, cancellationToken)
            ?? throw new NotFoundException(nameof(Promotion));

        promotion.Update(
            request.Name,
            request.Price,
            request.StartDate,
            request.EndDate,
            request.IsActive);

        await dbRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Promoção atualizada. PromotionId: {PromotionId}", externalId);
        return Result<PromotionResponseDto>.Success(promotion.ToResponse());
    }

    public async Task<Result<bool>> DeleteAsync(
        Guid externalId,
        CancellationToken cancellationToken = default)
    {
        var promotion = await promotionRepository.GetByIdAsync(externalId, cancellationToken)
            ?? throw new NotFoundException(nameof(Promotion));

        promotion.Deactivate();
        await dbRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Promoção excluída logicamente. PromotionId: {PromotionId}", externalId);
        return Result<bool>.Success(true);
    }

    private static async Task ValidateAsync<T>(IValidator<T> validator, T instance, CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(instance, cancellationToken);
        if (!validation.IsValid)
            throw new DomainValidationException(string.Join(" ", validation.Errors.Select(error => error.ErrorMessage)));
    }

}
