using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Application.Mappings;
using FiapCloudGames.Application.Results;
using FiapCloudGames.Domain.Entities;
using FiapCloudGames.Domain.Exceptions;
using FiapCloudGames.Infrastructure.Data.Interfaces;
using Microsoft.Extensions.Logging;

namespace FiapCloudGames.Application.Services;

public sealed class PurchaseService(
    IPurchaseRepository purchaseRepository,
    IGameRepository gameRepository,
    IDbRepository dbRepository,
    ICurrentUser currentUser,
    ILogger<PurchaseService> logger) : IPurchaseService
{
    public async Task<Result<PurchaseResponseDto>> PurchaseAsync(
        CreatePurchaseRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!currentUser.IsAuthenticated || currentUser.UserId is not long userId)
        {
            logger.LogWarning("Tentativa de compra sem usuário autenticado.");
            throw new UnauthorizedAccessException("Usuário não autenticado.");
        }

        var game = await gameRepository.GetByIdAsync(request.GameId, cancellationToken);
        if (game is null)
        {
            logger.LogWarning("Compra cancelada: jogo não encontrado. GameExternalId: {GameId}", request.GameId);
            throw new NotFoundException(nameof(Game));
        }

        if (game.IsDeleted)
        {
            logger.LogWarning("Compra cancelada: jogo excluído. GameExternalId: {GameId}", request.GameId);
            throw new BusinessException("Não é possível comprar um jogo excluído.");
        }

        if (await purchaseRepository.ExistsAsync(game.Id, userId, cancellationToken))
        {
            logger.LogWarning("Compra cancelada: compra duplicada. UserId: {UserId}, GameId: {GameId}", userId, game.Id);
            throw new ConflictException("Você já comprou este jogo.");
        }

        var now = DateTime.UtcNow;
        var promotion = await purchaseRepository.GetActivePromotionAsync(game.Id, now, cancellationToken);
        var finalPrice = promotion?.Price ?? game.Price;

        var purchase = new Purchase
        {
            GameId = game.Id,
            Game = game,
            PromotionId = promotion?.Id,
            Promotion = promotion,
            Price = finalPrice,
            PurchasedAt = now,
            CreatedByUserId = userId
        };

        await purchaseRepository.AddAsync(purchase, cancellationToken);
        await dbRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Compra realizada com sucesso. PurchaseId: {PurchaseId}, UserId: {UserId}, GameId: {GameId}, FinalPrice: {Price}",
            purchase.ExternalId,
            userId,
            request.GameId,
            finalPrice);

        return Result<PurchaseResponseDto>.Success(purchase.ToResponse());
    }

    public async Task<Result<IReadOnlyList<PurchaseResponseDto>>> GetMyPurchasesAsync(
        CancellationToken cancellationToken = default)
    {
        if (!currentUser.IsAuthenticated || currentUser.UserId is not long userId)
            throw new UnauthorizedAccessException("Usuário não autenticado.");

        var purchases = await purchaseRepository.GetByUserIdAsync(userId, cancellationToken);
        var response = purchases.Select(purchase => purchase.ToResponse()).ToList();

        logger.LogInformation("Compras consultadas com sucesso. UserId: {UserId}, Count: {Count}", userId, response.Count);
        return Result<IReadOnlyList<PurchaseResponseDto>>.Success(response);
    }
}
