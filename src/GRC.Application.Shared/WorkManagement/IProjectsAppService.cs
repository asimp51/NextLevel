using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Linq;
using GRC.MRM.Dtos;
using GRC.Authorization.Users.Dto;

namespace GRC.WorkManagement
{
    public interface IProjectsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProjectForViewDto>> GetAll(GetAllProjectsInput input);
        Task<ListResultDto<ProjectDto>> GetProjects(EntityDto input);
        Task<ProjectDto> MoveProject(MoveProjectInput input);
        Task<List<TaskStatusDto>> GetStatus();
        Task<List<UserListDto>> GetProjectUsers(int id);
        Task<GetProjectForViewDto> GetProjectForView(int id);
        Task<List<GetProjectForViewDto>> GetProjectChilds(int id, int action);
        Task<IQueryable<GetProjectForViewDto>> GetBoard(GetAllProjectsInput input);

        Task<List<dynamic>> UserListWithDepartment();

        Task<GetProjectForEditOutput> GetProjectForEdit(EntityDto input);

        Task<ProjectDto> CreateOrEdit(CreateOrEditProjectDto input);
       // Task CreateOrEdit(CreateOrEditProjectDto input);
        Task<long[]> GetSelectedUser(int? id);

        Task Delete(EntityDto input);

		Task<FileDto> GetProjectsToExcel(GetAllProjectsForExcelInput input);


        //Task<ProjectDto> CreateProject(CreateOrEditProjectDto input);

        //Task<ProjectDto> UpdateProject(CreateOrEditProjectDto input);


        //Task DeleteProject(EntityDto<int> input);

        //Task RemoveUserFromProject(UserToProjectInput input);


        //Task AddUsersToProject(UsersToProjectInput input);

    }
}