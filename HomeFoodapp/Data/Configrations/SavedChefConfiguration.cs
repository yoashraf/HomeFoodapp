using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configurations;

public class SavedChefConfiguration : IEntityTypeConfiguration<SavedChef>
{
    public void Configure(EntityTypeBuilder<SavedChef> builder)
    {
        builder.HasKey(e => e.Id);

        builder.HasIndex(e => new { e.CustomerId, e.ChefId })
               .IsUnique();

        builder.HasOne(e => e.Customer)
               .WithMany(c => c.SavedChefs)
               .HasForeignKey(e => e.CustomerId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(e => e.Chef)
               .WithMany(c => c.SavedByCustomers)
               .HasForeignKey(e => e.ChefId)
               .OnDelete(DeleteBehavior.NoAction);
    }
}