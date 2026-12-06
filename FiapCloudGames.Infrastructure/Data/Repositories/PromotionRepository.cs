using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Domain.Entities;
using FiapCloudGames.Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FiapCloudGames.Infrastructure.Data.Repositories;

public sealed class PromotionRepository(AppDbContext dbContext) : IPromotionRepository
{
    public Task AddAsync(Promotion promotion, CancellationToken cancellationToken = default) =>
        dbContext.Set<Promotion>().AddAsync(promotion, cancellationToken).AsTask();

    public async Task<IReadOnlyList<Promotion>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Set<Promotion>()
            .AsNoTracking()
            .Include(promotion => promotion.Game)
            .Where(promotion => !promotion.IsDeleted)
            .OrderByDescending(promotion => promotion.StartDate)
            .ToListAsync(cancellationToken);

    public Task<Promotion?> GetByIdAsync(Guid externalId, CancellationToken cancellationToken = default) =>
        dbContext.Set<Promotion>()
            .Include(promotion => promotion.Game)
            .FirstOrDefaultAsync(promotion =>
                promotion.ExternalId == externalId && !promotion.IsDeleted,
                cancellationToken);
}
