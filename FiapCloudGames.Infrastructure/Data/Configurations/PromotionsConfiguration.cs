using FiapCloudGames.Domain.Entities;
using FiapCloudGames.Infrastructure.Data.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FiapCloudGames.Infrastructure.Data.Configurations;

public class PromotionsConfiguration : AuditableEntityConfiguration<Promotion>
{
    protected override void OnEntityBuild(EntityTypeBuilder<Promotion> builder)
    {
        builder.ToTable("Promotions");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.GameId)
            .IsRequired();

        builder.Property(p => p.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(p => p.OldPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(p => p.StartDate)
            .IsRequired();

        builder.Property(p => p.EndDate)
            .IsRequired();

        builder.Property(p => p.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(p => p.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasOne(p => p.Game)
            .WithMany(g => g.Promotions)
            .HasForeignKey(p => p.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Purchases)
            .WithOne(p => p.Promotion)
            .HasForeignKey(p => p.PromotionId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(p => p.GameId);
    }
}
