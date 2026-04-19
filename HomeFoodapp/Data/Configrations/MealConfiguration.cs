using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class MealConfiguration : IEntityTypeConfiguration<Meal>
{
    public void Configure(EntityTypeBuilder<Meal> builder)
    {
        builder.HasKey(e => e.MealId);

        builder.Property(e => e.Name)
               .HasMaxLength(150)
               .IsRequired();

        builder.Property(e => e.Price)
               .HasColumnType("decimal(10,2)");

        builder.Property(e => e.ImageUrl)
               .HasMaxLength(500);

        builder.Property(e => e.CreatedAt)
               .HasDefaultValueSql("GETDATE()");

        builder.HasOne(e => e.Chef)
               .WithMany(c => c.Meals)
               .HasForeignKey(e => e.ChefId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Category)
               .WithMany(c => c.Meals)
               .HasForeignKey(e => e.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}