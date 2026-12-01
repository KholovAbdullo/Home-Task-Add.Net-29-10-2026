using Dapper;
using Domain.Filters;
using Domain.interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class StudentRepository(Database database) : IStudentRepository
{
    private Database database1=database;

    public async Task<bool> AddStudent(Students student)
    {
        database1.Students.Add(student);
        var res = await database1.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeleteStudent(int studentId)
    {
        var res = await database1.Students.FirstOrDefaultAsync(x=>x.Id==studentId);
        if (res != null)
        {
            database1.Students.Remove(res);
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<Students> GetStudent(int studentId)
    {
        var res = await database1.Students.Include(x=>x.StudentGroups).FirstOrDefaultAsync(x=>x.Id==studentId);
        if (res == null)
        {
            return null!;
        }

        return res;
    }

    public async Task<(List<Students> students, int TotalCount)> GetStudents(StudentsFilter filter)
    {
        IQueryable<Students> student = database1.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Fullname))
        {
            student = student.Where(x=>x.Fullname.ToLower().Contains(filter.Fullname.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            student = student.Where(x=>x.Email.ToLower().Contains(filter.Email.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.Phone))
        {
            student = student.Where(x=>x.Phone.Contains(filter.Phone));
        }

        var totalRecords = await student.CountAsync();

        var offset = ((long)filter.Page-1)*filter.PageSize;

        if (offset > int.MaxValue)
        {
            return (new List<Students>(), totalRecords);
        }

        var pageStudents = await student
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageStudents, totalRecords);
    }

    public async Task<int> GetTotalStudentsCount()
    {
        return await database1.Students.CountAsync();
    }

    public async Task<bool> UpdateStudent(int id, Students student)
    {
        var res = await database1.Students.FirstOrDefaultAsync(x=>x.Id==id);
        if (res != null)
        {
            res.Fullname=student.Fullname;
            res.Email=student.Email;
            res.Phone=student.Phone;
            res.EnrollmentDate=student.EnrollmentDate;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }
}
