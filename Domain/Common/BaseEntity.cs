namespace FiapCloudGames.Domain.Common;

public class BaseEntity
{
    public long Id { get; private set; }
    public Guid ExternalId { get; private set; } = Guid.NewGuid();
}
