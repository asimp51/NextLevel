using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.WorkManagement
{
    public interface IProjectDependenciesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProjectDependencyForViewDto>> GetAll(GetAllProjectDependenciesInput input);

        Task<GetProjectDependencyForViewDto> GetProjectDependencyForView(int id);

		Task<GetProjectDependencyForEditOutput> GetProjectDependencyForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditProjectDependencyDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetProjectDependenciesToExcel(GetAllProjectDependenciesForExcelInput input);

		
		Task<List<ProjectDependencyProjectLookupTableDto>> GetAllProjectForTableDropdown();
		
    }
}