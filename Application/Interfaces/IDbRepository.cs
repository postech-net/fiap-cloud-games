namespace FiapCloudGames.Application.Interfaces;

public interface IDbRepository
{
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
