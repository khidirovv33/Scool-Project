using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using _3DEducation.Domain.Entities;

namespace _3DEducation.Infrastructure.Persistence.Configurations;

public class LessonStepConfiguration : IEntityTypeConfiguration<LessonStep>
{
    public void Configure(EntityTypeBuilder<LessonStep> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Title).IsRequired().HasMaxLength(200);
        builder.Property(s => s.ObjectType).HasConversion<string>().HasMaxLength(20);

        builder.HasMany(s => s.Questions)
            .WithOne(q => q.LessonStep)
            .HasForeignKey(q => q.LessonStepId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
