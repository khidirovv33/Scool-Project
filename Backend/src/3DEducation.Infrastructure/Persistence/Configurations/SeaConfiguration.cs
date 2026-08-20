using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using _3DEducation.Domain.Entities;

namespace _3DEducation.Infrastructure.Persistence.Configurations;

public class SeaConfiguration : IEntityTypeConfiguration<Sea>
{
    public void Configure(EntityTypeBuilder<Sea> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(150);
    }
}
