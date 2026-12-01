using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class CoursesConfiguration : IEntityTypeConfiguration<Courses>
{
    public void Configure(EntityTypeBuilder<Courses> builder)
    {
        builder.HasKey(c=>c.Id);
        builder.Property(c=>c.Title).IsRequired().HasMaxLength(100);
        builder.Property(c=>c.Description).IsRequired().HasMaxLength(500);
        builder.Property(c=>c.DurationWeeks).IsRequired();
        builder.HasMany(c=>c.Groups).WithOne().OnDelete(DeleteBehavior.Cascade);
    }
}