namespace Application.DTOs.Courses;

public class CourseStatisticsDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public int StudentsCount { get; set; }
}
