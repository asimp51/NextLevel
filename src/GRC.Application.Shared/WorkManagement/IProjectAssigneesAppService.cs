using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.WorkManagement
{
    public interface IProjectAssigneesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProjectAssigneeForViewDto>> GetAll(GetAllProjectAssigneesInput input);

        Task<GetProjectAssigneeForViewDto> GetProjectAssigneeForView(int id);

		Task<GetProjectAssigneeForEditOutput> GetProjectAssigneeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditProjectAssigneeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetProjectAssigneesToExcel(GetAllProjectAssigneesForExcelInput input);

		
		Task<List<ProjectAssigneeProjectLookupTableDto>> GetAllProjectForTableDropdown();
		
		Task<List<ProjectAssigneeUserLookupTableDto>> GetAllUserForTableDropdown();
		
    }
}