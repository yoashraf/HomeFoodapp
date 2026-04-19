using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class DietaryPreferenceConfiguration : IEntityTypeConfiguration<DietaryPreference>
{
    public void Configure(EntityTypeBuilder<DietaryPreference> builder)
    {
        builder.HasKey(e => e.PreferenceId);

        builder.Property(e => e.DietType)
               .HasMaxLength(50)
               .IsRequired();

        builder.HasOne(e => e.User)
               .WithMany(u => u.DietaryPreferences)
               .HasForeignKey(e => e.UserId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}