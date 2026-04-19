using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.HasKey(e => e.AddressId);

        builder.Property(e => e.Governorate)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(e => e.City)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(e => e.Area)
               .HasMaxLength(100);

        builder.Property(e => e.Street)
               .HasMaxLength(200);

        builder.Property(e => e.BuildingNumber)
               .HasMaxLength(50);

        builder.Property(e => e.Floor)
               .HasMaxLength(50);

        builder.Property(e => e.ApartmentNumber)
               .HasMaxLength(50);

        builder.Property(e => e.Landmark)
               .HasMaxLength(250);

        builder.Property(e => e.Latitude)
               .HasColumnType("decimal(9,6)");

        builder.Property(e => e.Longitude)
               .HasColumnType("decimal(9,6)");

        builder.Property(e => e.CreatedAt)
               .HasDefaultValueSql("GETDATE()");
    }
}