using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Linq;
using GRC.MRM.Dtos;
using GRC.Authorization.Users.Dto;
using GRC.DocumentControl.Dtos;
using GRC.LookUps.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;

namespace GRC.WorkManagement
{
    public interface IProjectsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProjectForViewDto>> GetAll(GetAllProjectsInput input);
        Task<PagedResultDto<GetProjectForViewDto>> GetAllShared(GetAllProjectsInput input);
        Task<List<ProjectDto>> GetBreadcrumb(int id);
        Task<object> GetProjectTreeForView(int? id);
        Task<GetProjectForEditOutput> GetSpaceId(int? id);
        Task<string> UploadDocument(IFormFile files, string documentFolder);

        Task<List<DocumentManagementUserLookupTableDto>> GetSharedWith(int? Id);
        Task<ListResultDto<ProjectDto>> GetProjects(EntityDto input);
        Task<ProjectDto> MoveProject(MoveProjectInput input);
        Task<List<TaskStatusDto>> GetStatus(int? id);
        Task<List<DocumentManagementUserLookupTableDto>> GetStatuses(int? id);

        Task<List<DocumentManagementUserLookupTableDto>> GetPriorities();

        Task<List<UserListDto>> GetProjectUsers(int id);
        Task<GetProjectForViewDto> GetProjectForView(int id);
        Task<List<GetProjectForViewDto>> GetProjectChilds(int id, int action,int? direction);
        Task<GetProjectForViewDto> GetProjectParent(int id);
        Task<IQueryable<GetProjectForViewDto>> GetBoard(GetAllProjectsInput input);

        Task<IEnumerable<SelectListItem>> UserListWithDepartment(int? Id, int? type);
        Task<string[]> WorkingDays(int id);
        Task<GetProjectForEditOutput> GetProjectForEdit(EntityDto input);
        Task<WeekdayDto[]> GetWeekDays(int? id);
        Task<ProjectDto> CreateOrEdit(CreateOrEditProjectDto input);
        Task UpdateGantt(CreateOrEditProjectGanttDto input);
        Task ModalUpdateStartEndDate(CreateOrEditProjectDto input);
        Task ModalUpdateProgress(CreateOrEditProjectDto input);


        Task<dynamic> WMByStatusChart(int id);

        Task<dynamic> WMCountChart(int id);
        Task<dynamic> WMUserByStatusChart(int id);


        Task<ProjectDto> Update(CreateOrEditProjectDto input);

        Task<UserEditDto[]> GetSelectedUser(int? id);

        Task Delete(EntityDto input);

		Task<FileDto> GetProjectsToExcel(GetAllProjectsForExcelInput input);

        Task DeleteProject(EntityDto<int> input);

        Task RemoveUserFromProject(UserToProjectInput input);


        Task AddUsersToProject(UsersToProjectInput input);

    }
}