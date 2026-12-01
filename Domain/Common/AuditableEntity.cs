namespace FiapCloudGames.Domain.Common;

public class AuditableEntity : BaseEntity
{
    public string? CreatedBy { get; private set; }
    public DateTimeOffset CreatedAt { get; protected set; }
    public string? UpdateBy { get; private set; }
    public DateTimeOffset? UpdateAt { get; private set; }
}
