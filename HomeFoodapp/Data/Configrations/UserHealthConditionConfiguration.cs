using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class UserHealthConditionConfiguration : IEntityTypeConfiguration<UserHealthCondition>
{
    public void Configure(EntityTypeBuilder<UserHealthCondition> builder)
    {
        builder.HasKey(e => e.UserConditionId);

        builder.HasIndex(e => new { e.UserId, e.ConditionId })
               .IsUnique();

        builder.HasOne(e => e.User)
               .WithMany(u => u.UserHealthConditions)
               .HasForeignKey(e => e.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Condition)
               .WithMany(c => c.UserHealthConditions)
               .HasForeignKey(e => e.ConditionId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}