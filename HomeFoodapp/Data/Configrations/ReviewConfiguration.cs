using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(e => e.ReviewId);

        builder.Property(e => e.Type)
               .HasMaxLength(50)
               .IsRequired();

        builder.HasOne(e => e.Order)
               .WithOne(o => o.Review)
               .HasForeignKey<Review>(e => e.OrderId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => e.OrderId)
               .IsUnique();
    }
}