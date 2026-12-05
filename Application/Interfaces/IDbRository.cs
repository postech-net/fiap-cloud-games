namespace FiapCloudGames.Infrastructure.Data.Interfaces;

public interface IDbRository
{
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
