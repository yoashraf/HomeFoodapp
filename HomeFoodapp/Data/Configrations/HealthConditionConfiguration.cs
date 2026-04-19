using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeFoodapp.Data.Configrations;

public class HealthConditionConfiguration : IEntityTypeConfiguration<HealthCondition>
{
    public void Configure(EntityTypeBuilder<HealthCondition> builder)
    {
        builder.HasKey(e => e.ConditionId);

        builder.Property(e => e.ConditionName)
               .HasMaxLength(100)
               .IsRequired();
    }
}