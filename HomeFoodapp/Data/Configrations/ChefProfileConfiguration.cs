using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class ChefProfileConfiguration : IEntityTypeConfiguration<ChefProfile>
{
    public void Configure(EntityTypeBuilder<ChefProfile> builder)
    {
        builder.HasKey(e => e.ChefId);

        builder.Property(e => e.WorkingHours)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(e => e.Rating)
               .HasColumnType("decimal(3,2)");

        builder.HasOne(e => e.User)
               .WithOne(u => u.ChefProfile)
               .HasForeignKey<ChefProfile>(e => e.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Address)
               .WithMany(a => a.ChefProfiles)
               .HasForeignKey(e => e.AddressId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}