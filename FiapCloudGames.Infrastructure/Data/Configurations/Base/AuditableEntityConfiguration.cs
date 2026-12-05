using FiapCloudGames.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FiapCloudGames.Infrastructure.Data.Configurations.Base;

public class AuditableEntityConfiguration<T> : IEntityTypeConfiguration<T>
        where T : AuditableEntity
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.ExternalId)
            .IsRequired()
            .ValueGeneratedNever();

        builder.HasIndex(x => x.ExternalId)
            .IsUnique();

        builder.Property(x => x.CreatedByUserId)
            .IsRequired(false);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdateById)
            .IsRequired(false);

        builder.Property(x => x.UpdateAt)
            .IsRequired(false);

        builder.HasOne(x => x.CreatedByUser)
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.UpdateByUser)
            .WithMany()
            .HasForeignKey(x => x.UpdateById)
            .OnDelete(DeleteBehavior.Restrict);

        OnEntityBuild(builder);
    }

    protected virtual void OnEntityBuild(EntityTypeBuilder<T> builder) { }
}
