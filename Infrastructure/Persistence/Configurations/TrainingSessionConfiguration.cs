using JuniorFootball.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JuniorFootball.Infrastructure.Persistence.Configurations;

public class TrainingSessionConfiguration : IEntityTypeConfiguration<TrainingSession>
{
    public void Configure(EntityTypeBuilder<TrainingSession> builder)
    {
        builder.HasKey(ts => ts.Id);
        builder.Property(ts => ts.Title).IsRequired().HasMaxLength(200);
        builder.Property(ts => ts.Description).HasMaxLength(1000);

        builder.HasMany(ts => ts.Drills)
               .WithOne(d => d.TrainingSession)
               .HasForeignKey(d => d.TrainingSessionId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(ts => ts.UserSessions)
               .WithOne(uts => uts.TrainingSession)
               .HasForeignKey(uts => uts.TrainingSessionId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}