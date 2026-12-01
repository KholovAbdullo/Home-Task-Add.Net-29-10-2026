using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class GroupsConfiguration : IEntityTypeConfiguration<Groups>
{
    public void Configure(EntityTypeBuilder<Groups> builder)
    {
        builder.HasKey(g=>g.Id);
        builder.Property(g=>g.GroupName).IsRequired().HasMaxLength(100);
        builder.Property(g=>g.StartDate).IsRequired();
        builder.Property(g=>g.EndDate).IsRequired();
        builder.HasOne(g=>g.Courses).WithMany(c=>c.Groups).HasForeignKey(g=>g.CourseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(g=>g.Mentors).WithMany(m=>m.Groups).HasForeignKey(g=>g.MentorId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(g=>g.StudentGroups).WithOne(sg=>sg.Groups).HasForeignKey(sg=>sg.GroupId).OnDelete(DeleteBehavior.Cascade);
    }
}