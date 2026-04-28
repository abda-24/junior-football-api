using JuniorFootball.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JuniorFootball.Infrastructure.Persistence.Configurations;

public class TwinMediaConfiguration : IEntityTypeConfiguration<TwinMedia>
{
    public void Configure(EntityTypeBuilder<TwinMedia> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Url).IsRequired();
        builder.Property(x => x.MediaType).IsRequired().HasMaxLength(50);
    }
}