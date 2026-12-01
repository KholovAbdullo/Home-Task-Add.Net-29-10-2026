namespace Domain.Filters;

public class CoursesFilter
{
    public string? Title { get; set; }=null!;
    public string? Description { get; set; }=null!;
    public int? DurationWeeks { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
