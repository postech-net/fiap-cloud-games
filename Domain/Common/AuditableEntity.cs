namespace FiapCloudGames.Domain.Common;

public class AuditableEntity : BaseEntity
{
    public string? CreatedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string? UpdateBy { get; set; }
    public DateTimeOffset? UpdateAt { get; set; }
}
