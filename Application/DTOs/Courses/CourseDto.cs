using Application.DTOs.Groups;

namespace Application.DTOs.Courses;

public class CourseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int DurationWeeks { get; set; }
    public List<GroupDto> Groups { get; set; } = [];
}
