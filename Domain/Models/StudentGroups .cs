using Domain.Enames;

namespace Domain.Models;

public class StudentGroups
{
    public int StudentGroupId { get; set; }
    
    public int StudentId { get; set; }
    public Students Students { get; set; }=null!;

    public int GroupId { get; set; }
    public Groups Groups { get; set; }=null!;

    public StudentGroupsStatus Status { get; set; }
}