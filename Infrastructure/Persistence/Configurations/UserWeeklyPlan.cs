using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    internal class UserWeeklyPlanConfiguration : IEntityTypeConfiguration<UserWeeklyPlan>
    {
        public void Configure(EntityTypeBuilder<UserWeeklyPlan> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.User)
                   .WithMany()
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.TrainingSession)
                   .WithMany()
                   .HasForeignKey(x => x.TrainingSessionId) 
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.Day).IsRequired();
            builder.Property(x => x.IsCompleted).HasDefaultValue(false);
        }
    }
}