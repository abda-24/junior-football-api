using JuniorFootball.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JuniorFootball.Infrastructure.Persistence.Configurations;

public class VideoConfiguration : IEntityTypeConfiguration<Video>
{
    public void Configure(EntityTypeBuilder<Video> builder)
    {
        builder.HasKey(v => v.Id);
        builder.Property(v => v.VideoUrl).IsRequired();

        builder.Property(v => v.Status)
               .HasConversion<string>();

        builder.HasOne(v => v.AiReport)
               .WithOne(r => r.Video)
               .HasForeignKey<AiReport>(r => r.VideoId);
    }
}