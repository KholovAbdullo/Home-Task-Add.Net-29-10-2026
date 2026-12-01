using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class MentorsConfiguration : IEntityTypeConfiguration<Mentors>
{
    public void Configure(EntityTypeBuilder<Mentors> builder)
    {
        builder.HasKey(m=>m.Id);
        builder.Property(m=>m.Fullname).IsRequired().HasMaxLength(100);
        builder.Property(m=>m.Email).IsRequired().HasMaxLength(150);
        builder.Property(m=>m.Phone).IsRequired().HasMaxLength(30);
        builder.Property(m=>m.Specialization).IsRequired().HasMaxLength(100);
        builder.HasMany(m=>m.Groups).WithOne(g=>g.Mentors).HasForeignKey(g=>g.MentorId).OnDelete(DeleteBehavior.Restrict);
    }
}