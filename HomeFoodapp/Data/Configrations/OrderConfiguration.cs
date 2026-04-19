using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(e => e.OrderId);

        builder.Property(e => e.Status)
               .HasMaxLength(50)
               .IsRequired();

        builder.Property(e => e.TotalPrice)
               .HasColumnType("decimal(10,2)");

        builder.Property(e => e.CreatedAt)
               .HasDefaultValueSql("GETDATE()");

        builder.HasOne(e => e.Customer)
               .WithMany(c => c.Orders)
               .HasForeignKey(e => e.CustomerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Chef)
               .WithMany(c => c.Orders)
               .HasForeignKey(e => e.ChefId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}