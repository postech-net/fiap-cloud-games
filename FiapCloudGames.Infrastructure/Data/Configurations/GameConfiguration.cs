using FiapCloudGames.Domain.Entities;
using FiapCloudGames.Infrastructure.Data.Configurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FiapCloudGames.Infrastructure.Data.Configurations;

public class GameConfiguration : AuditableEntityConfiguration<Game>
{
    protected override void OnEntityBuild(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("Games");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(g => g.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(g => g.LaunchAt)
            .IsRequired();

        builder.Property(g => g.MinAge)
            .IsRequired();

        builder.Property(g => g.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(g => g.DeletedAt)
            .IsRequired(false);

        builder.HasMany(g => g.Promotions)
            .WithOne(p => p.Game)
            .HasForeignKey(p => p.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(g => g.Purchases)
            .WithOne(p => p.Game)
            .HasForeignKey(p => p.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(g => g.Name);
    }
}
