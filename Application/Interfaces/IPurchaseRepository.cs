using FiapCloudGames.Domain.Entities;

namespace FiapCloudGames.Application.Interfaces;

public interface IPurchaseRepository
{
    Task AddAsync(Purchase purchase, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(long gameId, long userId, CancellationToken cancellationToken = default);
    Task<Promotion?> GetActivePromotionAsync(long gameId, DateTime now, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Purchase>> GetByUserIdAsync(long userId, CancellationToken cancellationToken = default);
}
