namespace Domain.Filters;

public class MentorFilter
{
    public string? Fullname { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Specialization { get; set; }
    public int Page { get; set; }=1;
    public int PageSize { get; set; }=10;
}
