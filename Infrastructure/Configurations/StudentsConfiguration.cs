using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class StudentsConfiguration : IEntityTypeConfiguration<Students>
{
    public void Configure(EntityTypeBuilder<Students> builder)
    {
        builder.HasKey(s=>s.Id);
        builder.Property(s=>s.Fullname).IsRequired().HasMaxLength(100);
        builder.Property(s=>s.Email).IsRequired().HasMaxLength(150);
        builder.Property(s=>s.Phone).IsRequired().HasMaxLength(30);
        builder.Property(s=>s.EnrollmentDate).IsRequired();
        builder.HasMany(s=>s.StudentGroups).WithOne(sg=>sg.Students).HasForeignKey(sg=>sg.StudentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(s=>s.Email).IsUnique();
    }
}