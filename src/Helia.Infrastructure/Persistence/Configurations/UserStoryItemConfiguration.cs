using Helia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Helia.Infrastructure.Persistence.Configurations;

public class UserStoryItemConfiguration : IEntityTypeConfiguration<UserStoryItem>
{
    public void Configure(EntityTypeBuilder<UserStoryItem> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).HasMaxLength(120);
        b.Property(x => x.TimeText).HasMaxLength(50);
        b.Property(x => x.Location).HasMaxLength(120);

        b.HasOne(x => x.User)
            .WithMany(u => u.StoryItems)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}