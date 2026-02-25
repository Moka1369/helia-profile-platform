using Helia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Helia.Infrastructure.Persistence.Configurations;

public class UserStatConfiguration : IEntityTypeConfiguration<UserStat>
{
    public void Configure(EntityTypeBuilder<UserStat> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Icon).HasMaxLength(50);
        b.Property(x => x.Title).HasMaxLength(100);
        b.Property(x => x.Value).HasMaxLength(200);
        b.Property(x => x.SubText).HasMaxLength(200);

        b.HasOne(x => x.User)
            .WithMany(u => u.Stats)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}