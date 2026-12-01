using Dapper;
using Domain.Filters;
using Domain.interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class MentorRepository(Database database) : IMentorRepository
{
    private Database database1 = database;

    public async Task<bool> AddMentor(Mentors mentor)
    {
        database1.Mentors.Add(mentor);
        var res = await database1.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeleteMentor(int mentorId)
    {
        var res = await database1.Mentors.FirstOrDefaultAsync(x=>x.Id==mentorId);
        if (res != null)
        {
            database1.Mentors.Remove(res);
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<(List<Mentors> mentors, int TotalCount)> GetMentor(MentorFilter filter)
    {
        IQueryable<Mentors> mentor=database1.Mentors.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Fullname))
        {
            mentor = mentor.Where(x=>x.Fullname.ToLower().Contains(filter.Fullname.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            mentor = mentor.Where(x=>x.Email.ToLower().Contains(filter.Email.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.Phone))
        {
            mentor = mentor.Where(x=>x.Phone.Contains(filter.Phone));
        }

        if (!string.IsNullOrWhiteSpace(filter.Specialization))
        {
            mentor = mentor.Where(x=>x.Specialization.ToLower().Contains(filter.Specialization.ToLower()));
        }

        var totalRecords=await mentor.CountAsync();

        var offset = ((long)filter.Page-1)*filter.PageSize;

        if (offset>int.MaxValue)
        {
            return (new List<Mentors>(), totalRecords);
        }

        var pageMentors = await mentor
            .OrderBy(x=>x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageMentors, totalRecords);
    }


    public async Task<Mentors> GetMentors(int mentorId)
    {
        var res = await database1.Mentors.Include(x=>x.Groups).FirstOrDefaultAsync(x=>x.Id==mentorId);
        if (res == null)
        {
            return null!;
        }

        return res;
    }

    public async Task<int> GetTotalMentorsCount()
    {
        return await database1.Mentors.CountAsync();
    }

    public async Task<bool> UpdateMentor(int id, Mentors mentor)
    {
        var res = await database1.Mentors.FirstOrDefaultAsync(x=>x.Id==id);
        if (res != null)
        {
            res.Fullname=mentor.Fullname;
            res.Email=mentor.Email;
            res.Phone=mentor.Phone;
            res.Specialization=mentor.Specialization;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

}
