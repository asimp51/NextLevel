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
    public interface IProjectGoalsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProjectGoalForViewDto>> GetAll(GetAllProjectGoalsInput input);

        Task<GetProjectGoalForViewDto> GetProjectGoalForView(int id);

		Task<GetProjectGoalForEditOutput> GetProjectGoalForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditProjectGoalDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetProjectGoalsToExcel(GetAllProjectGoalsForExcelInput input);

		
		Task<List<ProjectGoalImprovementProjectLookupTableDto>> GetAllImprovementProjectForTableDropdown();
		
		Task<List<ProjectGoalGoalLookupTableDto>> GetAllGoalForTableDropdown();
		
    }
}