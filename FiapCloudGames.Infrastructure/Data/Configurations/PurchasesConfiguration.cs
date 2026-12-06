using FiapCloudGames.Domain.Entities;
using FiapCloudGames.Infrastructure.Data.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FiapCloudGames.Infrastructure.Data.Configurations;

public class PurchasesConfiguration : AuditableEntityConfiguration<Purchase>
{
    protected override void OnEntityBuild(EntityTypeBuilder<Purchase> builder)
    {
        builder.ToTable("Purchases");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.GameId)
            .IsRequired();

        builder.Property(p => p.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(p => p.PromotionId)
            .IsRequired(false);

        builder.Property(p => p.PurchasedAt)
            .IsRequired();

        builder.HasOne(p => p.Game)
            .WithMany(g => g.Purchases)
            .HasForeignKey(p => p.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Promotion)
            .WithMany(p => p.Purchases)
            .HasForeignKey(p => p.PromotionId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(p => p.CreatedByUser)
            .WithMany(user => user.CreatedPurchases)
            .HasForeignKey(p => p.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => new { p.GameId, p.CreatedByUserId })
            .IsUnique();
    }
}