using Dapper;
using Domain.Filters;
using Domain.interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class CourseRepository(Database database) : ICoursesRepository
{
    private Database database1 = database;

    public async Task<bool> AddCourses(Courses courses)
    {
        database1.Courses.Add(courses);
        var res = await database1.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeleteCourses(int courseId)
    {
        var res = await database1.Courses.FirstOrDefaultAsync(x=>x.Id==courseId);
        if (res != null)
        {
            database1.Courses.Remove(res);
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<Courses> GetCourse(int courseId)
    {
        var res = await database1.Courses.Include(x=>x.Groups).FirstOrDefaultAsync(x=>x.Id==courseId);
        if (res == null)
        {
            return null!;
        }

        return res;
    }

    public async Task<(List<Courses> courses, int TotalCount)> GetCourses(CoursesFilter filter)
    {
        IQueryable<Courses> course = database1.Courses.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            course=course.Where(x=>x.Title.ToLower().Contains(filter.Title.ToLower()));
        }
    
        if (!string.IsNullOrWhiteSpace(filter.Description))
        {
            course = course.Where(x=>x.Description.ToLower().Contains(filter.Description.ToLower()));
        }
    
        if (filter.DurationWeeks.HasValue)
        {
            course=course.Where(x=>x.DurationWeeks==filter.DurationWeeks);
        }
    
        var totalRecords = await course.CountAsync();
    
        var offset=((long)filter.Page-1)*filter.PageSize;
    
        if (offset>int.MaxValue)
        {
            return (new List<Courses>(), totalRecords);
        }
    
        var pageCourses=await course
            .OrderBy(x=>x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();
    
        return (pageCourses, totalRecords);
    }

    public async Task<List<Courses>> GetLeastPopularCourses()
    {
        return await database1.Courses.OrderBy(x=>x.Groups.Count).ToListAsync();
    }

    public async Task<Courses> GetMostPopularCourse()
    {
        var res = await database1.Courses.OrderByDescending(x=>x.Groups.Count).FirstOrDefaultAsync();
        return res!;
    }

    public async Task<List<Courses>> GetTopThreeCourses()
    {
        return await database1.Courses.OrderByDescending(x=>x.Groups.Count).Take(3).ToListAsync();
    }

    public async Task<int> GetTotalCoursesCount()
    {
        return await database1.Courses.CountAsync();
    }

    public async Task<bool> UpdateCourses(int id, Courses courses)
    {
        var res = await database1.Courses.FirstOrDefaultAsync(x=>x.Id==id);
        if (res != null)
        {
            res.Title=courses.Title;
            res.Description=courses.Description;
            res.DurationWeeks=courses.DurationWeeks;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }
}
