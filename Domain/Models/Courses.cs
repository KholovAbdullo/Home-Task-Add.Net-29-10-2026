namespace Domain.Models;

public class Courses
{
    public int Id { get; set; }
    public string Title { get; set; }=null!;
    public string Description { get; set; }=null!;
    public int DurationWeeks { get; set; }

    public List<Groups> Groups { get; set; }=[];
}
