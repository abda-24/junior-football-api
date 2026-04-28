using JuniorFootball.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JuniorFootball.Infrastructure.Persistence.Configurations;

public class AiReportConfiguration : IEntityTypeConfiguration<AiReport>
{
    public void Configure(EntityTypeBuilder<AiReport> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.DrillType).IsRequired().HasMaxLength(100);
        builder.Property(a => a.RecommendationsJson).IsRequired();

        builder.Property(a => a.VideoUrl).IsRequired(false).HasMaxLength(500);

        builder.HasOne(a => a.User)
               .WithMany()
               .HasForeignKey(a => a.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Video)
               .WithMany()
               .HasForeignKey(a => a.VideoId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.SetNull);
    }
}