using Dapper;
using Domain.Filters;
using Domain.interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class GroupsRepository(Database database) : IGroupsRepository
{
    private Database database1 = database;

    public async Task<bool> AddGroup(Groups group)
    {
        database1.Groups.Add(group);
        var res = await database1.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeleteGroup(int groupId)
    {
        var res = await database1.Groups.FirstOrDefaultAsync(x=>x.Id==groupId);
        if (res != null)
        {
            database1.Groups.Remove(res);
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<List<DateOnly>> GetAllStartDates()
    {
        return await database1.Groups.Select(x => x.StartDate).ToListAsync();
    }

    public async Task<List<Groups>> GetEmptyGroups()
    {
        return await database1.Groups.Where(x=>x.StudentGroups.Count==0).ToListAsync();
    }

    public async Task<Groups> GetGroup(int groupId)
    {
        var res = await database1.Groups.Include(x=>x.Courses).Include(x=>x.Mentors).Include(x=>x.StudentGroups).FirstOrDefaultAsync(x=>x.Id==groupId);
        if (res == null)
        {
            return null!;
        }

        return res;
    }

    public async Task<(List<Groups> groups, int TotalCount)> GetGroups(GroupsFilter filter)
    {
        IQueryable<Groups> group=database1.Groups.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.GroupName))
        {
            group = group.Where(x=>x.GroupName.ToLower().Contains(filter.GroupName.ToLower()));
        }

        if (filter.CourseId.HasValue)
        {
            group = group.Where(x=>x.CourseId==filter.CourseId);
        }

        if (filter.MentorId.HasValue)
        {
            group = group.Where(x=>x.MentorId==filter.MentorId);
        }

        if (filter.StartDate.HasValue)
        {
            group = group.Where(x=>x.StartDate==filter.StartDate);
        }

        if (filter.EndDate.HasValue)
        {
            group = group.Where(x=>x.EndDate==filter.EndDate);
        }

        var totalRecords = await group.CountAsync();

        var offset = ((long)filter.Page-1)*filter.PageSize;

        if (offset>int.MaxValue)
        {
            return (new List<Groups>(), totalRecords);
        }

        var pageGroups=await group
            .OrderBy(x=>x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageGroups, totalRecords);
    }

    public async Task<int> GetTotalGroupsCount()
    {
        return await database1.Groups.CountAsync();
    }

    public async Task<bool> UpdateGroup(int id, Groups group)
    {
        var res = await database1.Groups.FirstOrDefaultAsync(x=>x.Id==id);
        if (res != null)
        {
            res.GroupName=group.GroupName;
            res.CourseId=group.CourseId;
            res.MentorId=group.MentorId;
            res.StartDate=group.StartDate;
            res.EndDate=group.EndDate;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }
}
