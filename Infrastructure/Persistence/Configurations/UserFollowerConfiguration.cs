using JuniorFootball.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JuniorFootball.Infrastructure.Persistence.Configurations;

public class UserFollowerConfiguration : IEntityTypeConfiguration<UserFollower>
{
    public void Configure(EntityTypeBuilder<UserFollower> builder)
    {
        builder.HasKey(uf => new { uf.ObserverId, uf.TargetId });

        builder.HasOne(uf => uf.Observer)
               .WithMany(u => u.Followings)
               .HasForeignKey(uf => uf.ObserverId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(uf => uf.Target)
               .WithMany(u => u.Followers)
               .HasForeignKey(uf => uf.TargetId)
               .OnDelete(DeleteBehavior.NoAction);
    }
}