using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(e => e.PaymentId);

        builder.Property(e => e.Amount)
               .HasColumnType("decimal(10,2)");

        builder.Property(e => e.PaymentMethod)
               .HasMaxLength(50)
               .IsRequired();

        builder.Property(e => e.PaymentStatus)
               .HasMaxLength(50)
               .IsRequired();

        builder.Property(e => e.TransactionId)
               .HasMaxLength(100);

        builder.HasOne(e => e.Order)
               .WithOne(o => o.Payment)
               .HasForeignKey<Payment>(e => e.OrderId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}