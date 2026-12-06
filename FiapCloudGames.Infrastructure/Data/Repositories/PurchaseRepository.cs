using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Domain.Entities;
using FiapCloudGames.Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FiapCloudGames.Infrastructure.Data.Repositories;

public sealed class PurchaseRepository(AppDbContext dbContext) : IPurchaseRepository
{
    public Task AddAsync(Purchase purchase, CancellationToken cancellationToken = default) =>
        dbContext.Set<Purchase>().AddAsync(purchase, cancellationToken).AsTask();

    public Task<bool> ExistsAsync(long gameId, long userId, CancellationToken cancellationToken = default) =>
        dbContext.Set<Purchase>().AnyAsync(
            purchase => purchase.GameId == gameId && purchase.CreatedByUserId == userId,
            cancellationToken);

    public Task<Promotion?> GetActivePromotionAsync(
        long gameId,
        DateTime now,
        CancellationToken cancellationToken = default) =>
        dbContext.Set<Promotion>()
            .Where(promotion =>
                promotion.GameId == gameId &&
                promotion.IsActive &&
                !promotion.IsDeleted &&
                promotion.StartDate <= now &&
                promotion.EndDate >= now)
            .OrderByDescending(promotion => promotion.StartDate)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<Purchase>> GetByUserIdAsync(
        long userId,
        CancellationToken cancellationToken = default) =>
        await dbContext.Set<Purchase>()
            .AsNoTracking()
            .Include(purchase => purchase.Game)
            .Include(purchase => purchase.Promotion)
            .Where(purchase => purchase.CreatedByUserId == userId)
            .OrderByDescending(purchase => purchase.PurchasedAt)
            .ToListAsync(cancellationToken);
}
