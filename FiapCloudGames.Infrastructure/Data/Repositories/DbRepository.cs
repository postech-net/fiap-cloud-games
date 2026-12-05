using FiapCloudGames.Infrastructure.Data.Interfaces;
using FiapCloudGames.Infrastructure.Data.Persistence;

namespace FiapCloudGames.Infrastructure.Data.Repositories;

public class DbRepository(AppDbContext dbContext) : IDbRepository
{
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
