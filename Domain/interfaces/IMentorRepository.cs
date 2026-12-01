using Domain.Filters;
using Domain.Models;

namespace Domain.interfaces;

public interface IMentorRepository
{
    Task<bool> AddMentor(Mentors mentor);
    Task<bool> UpdateMentor(int id,Mentors mentor);
    Task<bool> DeleteMentor(int mentorId);
    Task<Mentors> GetMentors(int mentorId);
    Task<(List<Mentors> mentors, int TotalCount)> GetMentor(MentorFilter filter);
    Task<int> GetTotalMentorsCount();
}
