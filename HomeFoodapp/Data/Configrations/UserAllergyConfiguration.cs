using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class UserAllergyConfiguration : IEntityTypeConfiguration<UserAllergy>
{
    public void Configure(EntityTypeBuilder<UserAllergy> builder)
    {
        builder.HasKey(e => e.UserAllergyId);

        builder.HasIndex(e => new { e.UserId, e.AllergyId })
               .IsUnique();

        builder.HasOne(e => e.User)
               .WithMany(u => u.UserAllergies)
               .HasForeignKey(e => e.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Allergy)
               .WithMany(a => a.UserAllergies)
               .HasForeignKey(e => e.AllergyId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}