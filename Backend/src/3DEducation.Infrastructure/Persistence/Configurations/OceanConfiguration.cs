using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using _3DEducation.Domain.Entities;

namespace _3DEducation.Infrastructure.Persistence.Configurations;

public class OceanConfiguration : IEntityTypeConfiguration<Ocean>
{
    public void Configure(EntityTypeBuilder<Ocean> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Name)
            .IsRequired()
            .HasMaxLength(150);
    }
}
