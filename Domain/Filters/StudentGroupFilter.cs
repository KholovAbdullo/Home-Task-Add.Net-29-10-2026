using Domain.Enames;

namespace Domain.Filters;

public class StudentGroupFilter
{
    public int? StudentId { get; set; }
    public int? GroupId { get; set; }
    public StudentGroupsStatus? Status { get; set; }
    public int Page { get; set; }=1;
    public int PageSize { get; set; }=10;
}
