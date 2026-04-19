using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(e => e.UserId);

        builder.Property(e => e.Name)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(e => e.Email)
               .HasMaxLength(150)
               .IsRequired();

        builder.HasIndex(e => e.Email)
               .IsUnique();

        builder.Property(e => e.Phone)
               .HasMaxLength(30)
               .IsRequired();

        builder.Property(e => e.Password)
               .HasMaxLength(255)
               .IsRequired();

        builder.Property(e => e.Role)
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(e => e.CreatedAt)
               .HasDefaultValueSql("GETDATE()");
    }
}