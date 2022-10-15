using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Web.Mvc;

namespace GRC.WorkManagement
{
    public interface IProjectsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProjectForViewDto>> GetAll(GetAllProjectsInput input);
        Task<ListResultDto<ProjectDto>> GetProjects(EntityDto input);
        Task<ProjectDto> MoveProject(MoveProjectInput input);

        Task<GetProjectForViewDto> GetProjectForView(int id);
        Task<List<dynamic>> UserListWithDepartment();

        Task<GetProjectForEditOutput> GetProjectForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditProjectDto input);

        Task<long[]> GetSelectedUser(int? id);

        Task Delete(EntityDto input);

		Task<FileDto> GetProjectsToExcel(GetAllProjectsForExcelInput input);

		
    }
}