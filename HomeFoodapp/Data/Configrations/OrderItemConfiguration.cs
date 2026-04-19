using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(e => e.OrderItemId);

        builder.Property(e => e.Price)
               .HasColumnType("decimal(10,2)");

        builder.HasOne(e => e.Order)
               .WithMany(o => o.Items)
               .HasForeignKey(e => e.OrderId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Meal)
               .WithMany(m => m.OrderItems)
               .HasForeignKey(e => e.MealId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}