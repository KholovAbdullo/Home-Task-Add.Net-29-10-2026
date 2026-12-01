using Dapper;
using Domain.Filters;
using Domain.interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class StudentGroupRepository(Database database) : IStudentGroupsRepository
{
    private Database database1 = database;

    public async Task<bool> AddStudentGroup(StudentGroups group)
    {
        database1.StudentGroups.Add(group);
        var res = await database1.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeleteStudentGroup(int groupId)
    {
        var res = await database1.StudentGroups.FirstOrDefaultAsync(x=>x.StudentGroupId==groupId);
        if (res != null)
        {
            database1.StudentGroups.Remove(res);
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<List<Groups>> GetEmptyGroups()
    {
        return await database1.Groups.Where(x=>x.StudentGroups.Count==0).ToListAsync();
    }

    public async Task<StudentGroups> GetStudentGroup(int groupId)
    {
        var res = await database1.StudentGroups.Include(x=>x.Students).Include(x=>x.Groups).FirstOrDefaultAsync(x=>x.StudentGroupId==groupId);
        if (res == null)
        {
            return null!;
        }

        return res;
    }

    public async Task<(List<StudentGroups> studentGroups, int TotalCount)> GetStudentGroups(StudentGroupFilter filter)
    {
        IQueryable<StudentGroups> studentGroup = database1.StudentGroups.AsNoTracking();

        if (filter.StudentId.HasValue)
        {
            studentGroup = studentGroup.Where(x=>x.StudentId==filter.StudentId);
        }

        if (filter.GroupId.HasValue)
        {
            studentGroup = studentGroup.Where(x=>x.GroupId==filter.GroupId);
        }

        if (filter.Status.HasValue)
        {
            studentGroup = studentGroup.Where(x=>x.Status==filter.Status);
        }

        var totalRecords=await studentGroup.CountAsync();

        var offset = ((long)filter.Page-1)*filter.PageSize;

        if (offset>int.MaxValue)
        {
            return (new List<StudentGroups>(), totalRecords);
        }

        var pageStudentGroups = await studentGroup
            .OrderBy(x=>x.StudentGroupId)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageStudentGroups, totalRecords);
    }

    public async Task<bool> UpdateStudentGroup(int id, StudentGroups group)
    {
        var res = await database1.StudentGroups.FirstOrDefaultAsync(x=>x.StudentGroupId==id);
        if (res != null)
        {
            res.StudentId=group.StudentId;
            res.GroupId=group.GroupId;
            res.Status=group.Status;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

}
