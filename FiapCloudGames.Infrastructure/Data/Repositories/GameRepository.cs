using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Domain.Entities;
using FiapCloudGames.Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FiapCloudGames.Infrastructure.Data.Repositories;

public class GameRepository(AppDbContext dbContext) : IGameRepository
{
    public Task AddAsync(Game game, CancellationToken cancellationToken = default)
        => dbContext.Set<Game>().AddAsync(game, cancellationToken).AsTask();

    public async Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken cancellationToken = default)
        => await dbContext.Set<Game>()
        .AsNoTracking()
        .OrderBy(game => game.Name)
        .ToListAsync(cancellationToken);

    public async Task UpdateAsync(Game game, CancellationToken cancellationToken = default) =>
        dbContext.Set<Game>().Update(game);

    public async Task<Game?> GetByIdAsync(Guid externalId, CancellationToken cancellationToken = default)
        => await dbContext.Set<Game>().FirstOrDefaultAsync(u => u.ExternalId == externalId, cancellationToken);
}
