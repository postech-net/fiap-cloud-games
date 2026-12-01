using FiapCloudGames.Domain.Entities;

namespace FiapCloudGames.Domain.Common;

public class AuditableEntity : BaseEntity
{
    public long CreatedByUserId { get; set; }
    public required User CreatedByUser { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public long UpdateById { get; set; }
    public required User UpdateByUser { get; set; }
    public DateTimeOffset? UpdateAt { get; set; }
}
