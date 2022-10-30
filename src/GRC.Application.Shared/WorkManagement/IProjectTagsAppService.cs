using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.WorkManagement
{
    public interface IProjectTagsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProjectTagForViewDto>> GetAll(GetAllProjectTagsInput input);

        Task<GetProjectTagForViewDto> GetProjectTagForView(int id);

		Task<GetProjectTagForEditOutput> GetProjectTagForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditProjectTagDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetProjectTagsToExcel(GetAllProjectTagsForExcelInput input);

		
		Task<List<ProjectTagProjectLookupTableDto>> GetAllProjectForTableDropdown();
		
    }
}