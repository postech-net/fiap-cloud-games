namespace FiapCloudGames.Infrastructure.Data.Interfaces;

public interface IDbRepository
{
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
