namespace Domain.Models;

public class Students
{
    public int Id { get; set; }
    public string Fullname { get; set; }=null!;
    public string Email { get; set; }=null!;
    public string Phone { get; set; }=null!;
    public DateOnly EnrollmentDate { get; set; }

    public List<StudentGroups> StudentGroups { get; set; }=[];
}