using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Improvement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.Improvement
{
    public interface IProjectResourcesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProjectResourceForViewDto>> GetAll(GetAllProjectResourcesInput input);

        Task<GetProjectResourceForViewDto> GetProjectResourceForView(int id);

		Task<GetProjectResourceForEditOutput> GetProjectResourceForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditProjectResourceDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetProjectResourcesToExcel(GetAllProjectResourcesForExcelInput input);

		
		Task<List<ProjectResourceImprovementProjectLookupTableDto>> GetAllImprovementProjectForTableDropdown();
		
		Task<List<ProjectResourceRequiredResouseLookupTableDto>> GetAllRequiredResouseForTableDropdown();
		
    }
}