namespace Domain.Models;

public class Groups
{
    public int Id { get; set; }
    public string GroupName { get; set; }=null!;
    public int CourseId { get; set; }
    public Courses Courses { get; set; }=null!;

    public int MentorId { get; set; }
    public Mentors Mentors { get; set; }=null!;
    
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public List<StudentGroups> StudentGroups { get; set; }=[];
}
