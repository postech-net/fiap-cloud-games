using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Application.Mappings;
using FiapCloudGames.Application.Results;
using FiapCloudGames.Domain.Entities;
using FiapCloudGames.Domain.Exceptions;
using FiapCloudGames.Infrastructure.Data.Interfaces;
using FluentValidation;
using Microsoft.Extensions.Logging;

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

        if (game.IsDeleted)
            throw new BusinessException("Não é possível criar promoção para um jogo excluído.");

        if (request.Price >= game.Price)
            throw new BusinessException("O preço promocional deve ser menor que o preço original do jogo.");

        var promotion = new Promotion
        {
            GameId = game.Id,
            Game = game,
            Name = request.Name.Trim(),
            Price = request.Price,
            OldPrice = game.Price,
            StartDate = EnsureUtc(request.StartDate),
            EndDate = EnsureUtc(request.EndDate),
            IsActive = request.IsActive,
            IsDeleted = false
        };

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

        if (request.Price >= promotion.Game.Price)
            throw new BusinessException("O preço promocional deve ser menor que o preço original do jogo.");

        promotion.Name = request.Name.Trim();
        promotion.Price = request.Price;
        promotion.OldPrice = promotion.Game.Price;
        promotion.StartDate = EnsureUtc(request.StartDate);
        promotion.EndDate = EnsureUtc(request.EndDate);
        promotion.IsActive = request.IsActive;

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

        promotion.IsDeleted = true;
        promotion.IsActive = false;
        await dbRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Promoção excluída logicamente. PromotionId: {PromotionId}", externalId);
        return Result<bool>.Success(true);
    }

    private static async Task ValidateAsync<T>(IValidator<T> validator, T instance, CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(instance, cancellationToken);
        if (!validation.IsValid)
            throw new BusinessException(string.Join(" ", validation.Errors.Select(error => error.ErrorMessage)));
    }

    private static DateTime EnsureUtc(DateTime value)
    {
        if (value.Kind == DateTimeKind.Utc)
            return value;

        return value.ToUniversalTime();
    }
}
