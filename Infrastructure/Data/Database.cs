using Domain.Models;
using Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class Database(DbContextOptions<Database> options):DbContext(options)
{
    public DbSet<Courses> Courses { get; set; }
    public DbSet<Groups> Groups { get; set; }
    public DbSet<Mentors> Mentors { get; set; }
    public DbSet<StudentGroups> StudentGroups { get; set; }
    public DbSet<Students> Students { get; set; }
    public DbSet<AppUser> AppUsers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CoursesConfiguration());
        modelBuilder.ApplyConfiguration(new GroupsConfiguration());
        modelBuilder.ApplyConfiguration(new MentorsConfiguration());
        modelBuilder.ApplyConfiguration(new StudentGroupsConfiguration());
        modelBuilder.ApplyConfiguration(new StudentsConfiguration());
    }

}
