using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using _3DEducation.Domain.Entities;

namespace _3DEducation.Infrastructure.Persistence.Configurations;

public class MountainConfiguration : IEntityTypeConfiguration<Mountain>
{
    public void Configure(EntityTypeBuilder<Mountain> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasOne(m => m.Country)
            .WithMany(c => c.Mountains)
            .HasForeignKey(m => m.CountryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
