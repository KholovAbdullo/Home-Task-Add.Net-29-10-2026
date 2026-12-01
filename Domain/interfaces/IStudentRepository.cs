using Domain.Filters;
using Domain.Models;

namespace Domain.interfaces;

public interface IStudentRepository
{
    Task<bool> AddStudent(Students student);
    Task<bool> UpdateStudent(int id,Students student);
    Task<bool> DeleteStudent(int studentId);
    Task<Students> GetStudent(int studentId);
    Task<(List<Students> students, int TotalCount)> GetStudents(StudentsFilter filter);
    Task<int> GetTotalStudentsCount();
}
