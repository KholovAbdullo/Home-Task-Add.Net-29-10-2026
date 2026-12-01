using Domain.Filters;
using Domain.Models;

namespace Domain.interfaces;

public interface IGroupsRepository
{
    Task<bool> AddGroup(Groups group);
    Task<bool> UpdateGroup(int id,Groups group);
    Task<bool> DeleteGroup(int groupId);
    Task<Groups> GetGroup(int groupId);
    Task<(List<Groups> groups, int TotalCount)> GetGroups(GroupsFilter filter);
    Task<int> GetTotalGroupsCount();
    Task<List<DateOnly>> GetAllStartDates();
    Task<List<Groups>> GetEmptyGroups();
}
