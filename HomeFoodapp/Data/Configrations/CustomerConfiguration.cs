using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(e => e.CustomerId);

        builder.HasOne(e => e.User)
               .WithOne(u => u.Customer)
               .HasForeignKey<Customer>(e => e.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Address)
               .WithMany(a => a.Customers)
               .HasForeignKey(e => e.AddressId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}