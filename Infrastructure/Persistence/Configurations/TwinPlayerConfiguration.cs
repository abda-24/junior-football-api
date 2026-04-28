using JuniorFootball.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JuniorFootball.Infrastructure.Persistence.Configurations;

public class TwinPlayerConfiguration : IEntityTypeConfiguration<TwinPlayer>
{
    public void Configure(EntityTypeBuilder<TwinPlayer> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);

        builder.HasMany(x => x.MediaGallery)
               .WithOne(x => x.TwinPlayer)
               .HasForeignKey(x => x.TwinPlayerId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}