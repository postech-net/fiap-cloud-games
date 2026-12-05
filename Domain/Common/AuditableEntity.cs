using FiapCloudGames.Domain.Entities;

namespace FiapCloudGames.Domain.Common;

public class AuditableEntity : BaseEntity
{

    public long? CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public long? UpdateById { get; set; }
    public User? UpdateByUser { get; set; }

    public DateTimeOffset? UpdateAt { get; set; }
}
