using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class AllergyConfiguration : IEntityTypeConfiguration<Allergy>
{
    public void Configure(EntityTypeBuilder<Allergy> builder)
    {
        builder.HasKey(e => e.AllergyId);

        builder.Property(e => e.AllergyName)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(e => e.Severity)
               .HasMaxLength(50);
    }
}
