using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class WishlistRequestConfiguration : IEntityTypeConfiguration<WishlistRequest>
{
    public void Configure(EntityTypeBuilder<WishlistRequest> builder)
    {
        builder.HasKey(e => e.RequestId);

        builder.Property(e => e.MealName)
               .HasMaxLength(150)
               .IsRequired();

        builder.Property(e => e.Category)
               .HasMaxLength(80);

        builder.Property(e => e.Status)
               .HasMaxLength(50)
               .IsRequired();

        builder.Property(e => e.CreatedAt)
               .HasDefaultValueSql("GETDATE()");

        builder.HasOne(e => e.Customer)
               .WithMany(c => c.WishlistRequests)
               .HasForeignKey(e => e.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}