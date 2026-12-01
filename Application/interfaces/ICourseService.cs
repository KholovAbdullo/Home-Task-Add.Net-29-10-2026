using Application.DTOs.Courses;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.interfaces;

public interface ICourseService
{
    Task<ApiResponse<bool>> AddCourses(CreateCourseDto courseDto);
    Task<ApiResponse<bool>> UpdateCourses(int id,UpdateCourseDto courseDto);
    Task<ApiResponse<bool>> DeleteCourses(int courseId);
    Task<ApiResponse<CourseDto>> GetCourse(int courseId);
    Task<PagedResponse<List<CourseDto>>> GetCourses(CoursesFilter filter);
    Task<ApiResponse<CourseStatisticsDto>> GetMostPopularCourse();
    Task<ApiResponse<List<CourseStatisticsDto>>> GetLeastPopularCourses();
    Task<ApiResponse<List<CourseStatisticsDto>>> GetTopThreeCourses();
}
