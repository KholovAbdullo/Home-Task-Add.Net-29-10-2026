namespace Domain.Models;

public class Mentors
{
    public int Id { get; set; }
    public string Fullname { get; set; }=null!;
    public string Email { get; set; }=null!;
    public string Phone { get; set; }=null!;
    public string Specialization { get; set; }=null!;

    public List<Groups> Groups { get; set; }=[];
}
