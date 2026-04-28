using JuniorFootball.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JuniorFootball.Infrastructure.Persistence.Configurations;

public class UserTrainingSessionConfiguration : IEntityTypeConfiguration<UserTrainingSession>
{
    public void Configure(EntityTypeBuilder<UserTrainingSession> builder)
    {
        builder.HasKey(uts => uts.Id);

        builder.HasOne(uts => uts.User)
               .WithMany(u => u.TrainingSessions)
               .HasForeignKey(uts => uts.UserId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(uts => uts.TrainingSession)
               .WithMany(ts => ts.UserSessions)
               .HasForeignKey(uts => uts.TrainingSessionId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}