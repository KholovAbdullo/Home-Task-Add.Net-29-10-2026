using Domain.Filters;
using Domain.Models;

namespace Domain.interfaces;

public interface ICoursesRepository
{
    Task<bool> AddCourses(Courses courses);
    Task<bool> UpdateCourses(int id,Courses courses);
    Task<bool> DeleteCourses(int courseId);
    Task<Courses> GetCourse(int courseId);
    Task<(List<Courses> courses, int TotalCount)> GetCourses(CoursesFilter filter);
    Task<int> GetTotalCoursesCount();
    Task<Courses> GetMostPopularCourse();
    Task<List<Courses>> GetLeastPopularCourses();
    Task<List<Courses>> GetTopThreeCourses();
}
