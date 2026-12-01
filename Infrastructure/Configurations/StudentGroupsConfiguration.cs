using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class StudentGroupsConfiguration : IEntityTypeConfiguration<StudentGroups>
{
    public void Configure(EntityTypeBuilder<StudentGroups> builder)
    {
        builder.HasKey(sg=>sg.StudentGroupId);
        builder.Property(sg=>sg.Status).IsRequired().HasConversion<string>();
        builder.HasOne(sg=>sg.Students).WithMany(s=>s.StudentGroups).HasForeignKey(sg=>sg.StudentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(sg=>sg.Groups).WithMany(g=>g.StudentGroups).HasForeignKey(sg=>sg.GroupId).OnDelete(DeleteBehavior.Cascade);
    }
}