using Application.DTOs.StudentGroups;

namespace Application.DTOs.Groups;

public class GroupDto
{
    public int Id { get; set; }
    public string GroupName { get; set; }=null!;
    public int CourseId { get; set; }
    public int MentorId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public List<StudentGroupDto> StudentGroups { get; set; } = [];
}
