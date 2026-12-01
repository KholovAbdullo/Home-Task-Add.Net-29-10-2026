namespace Domain.Filters;

public class GroupsFilter
{
    public string? GroupName { get; set; }=null!;
    public int? CourseId { get; set; }
    public int? MentorId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int Page { get; set; }=1;
    public int PageSize { get; set; }=10;
}
