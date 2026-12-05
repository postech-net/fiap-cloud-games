using FiapCloudGames.Domain.Entities;

namespace FiapCloudGames.Application.Interfaces;

public interface IGameRepository
{
    Task AddAsync(Game game, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken cancellationToken = default);
    Task UpdateAsync(Game game, CancellationToken cancellationToken = default);
    Task<Game?> GetByIdAsync(Guid externalId, CancellationToken cancellationToken = default);
}
