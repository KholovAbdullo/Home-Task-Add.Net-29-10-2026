using System.Net;
using Application.DTOs.Groups;
using Application.DTOs.StudentGroups;
using Application.interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.interfaces;
using Domain.Models;

namespace Application.Services;

public class StudentGroupsService(IStudentGroupsRepository studentGroupRepository) : IStudentGroupsService
{
    private IStudentGroupsRepository studentGroupRepository1 = studentGroupRepository;

    public async Task<ApiResponse<bool>> AddStudentGroup(CreateStudentGroupDto group)
    {
        var groups = new StudentGroups()
        {
            StudentId = group.StudentId,
            GroupId = group.GroupId,
            Status = group.Status
        };

        var res = await studentGroupRepository1.AddStudentGroup(groups);

        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Added!",res);
    }


    public async Task<ApiResponse<bool>> DeleteStudentGroup(int groupId)
    {
        var res = await studentGroupRepository1.DeleteStudentGroup(groupId);

        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not Deleted!", res);
    }

    public async Task<ApiResponse<List<GroupDto>>> GetEmptyGroups()
    {
        var groups = await studentGroupRepository1.GetEmptyGroups();
        var result = groups.Select(x => new GroupDto
        {
            Id = x.Id,
            GroupName = x.GroupName,
            CourseId = x.CourseId,
            MentorId = x.MentorId,
            StartDate = x.StartDate,
            EndDate = x.EndDate
        }).ToList();
        return new ApiResponse<List<GroupDto>>(HttpStatusCode.OK,"Success",result);
    }


    public async Task<ApiResponse<StudentGroupDto>> GetStudentGroup(int groupId)
    {
        var res = await studentGroupRepository1.GetStudentGroup(groupId);
        if(res == null)
        {
            return new ApiResponse<StudentGroupDto>(HttpStatusCode.NotFound, "StudentGroup not found!", null!);
        }

        var group = new StudentGroupDto()
        {
            StudentGroupId = res.StudentGroupId,
            StudentId = res.StudentId,
            GroupId = res.GroupId,
            Status = res.Status
        };

        return new ApiResponse<StudentGroupDto>(HttpStatusCode.OK, "StudentGroup!",group);
    }

    public async Task<PagedResponse<List<StudentGroupDto>>> GetStudentGroups(StudentGroupFilter filter)
    {
        filter ??= new StudentGroupFilter();
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);
        var (student, totalRecords) = await studentGroupRepository1.GetStudentGroups(filter);
        var group = student.Select(sg=>new StudentGroupDto
        {
            StudentGroupId = sg.StudentGroupId,
            StudentId = sg.StudentId,
            GroupId = sg.GroupId,
            Status = sg.Status
        }).ToList();

        var totalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);
        return new PagedResponse<List<StudentGroupDto>>(HttpStatusCode.OK, "List StudentGroups!",group,totalRecords,filter.Page,filter.PageSize,totalPages);
    }

    public async Task<ApiResponse<bool>> UpdateStudentGroup(int id, UpdateStudentGroupDto group)
    {
        var groups = new StudentGroups()
        {
            StudentId = group.StudentId,
            GroupId = group.GroupId,
            Status = group.Status
        };

        var res = await studentGroupRepository1.UpdateStudentGroup(id,groups);

        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Update!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Update!",res);
    }
}
