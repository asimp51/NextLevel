using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Improvement.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.Improvement
{
    public interface IProjectBudgetsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProjectBudgetForViewDto>> GetAll(GetAllProjectBudgetsInput input);

        Task<GetProjectBudgetForViewDto> GetProjectBudgetForView(int id);

		Task<GetProjectBudgetForEditOutput> GetProjectBudgetForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditProjectBudgetDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetProjectBudgetsToExcel(GetAllProjectBudgetsForExcelInput input);

		
		Task<List<ProjectBudgetImprovementProjectLookupTableDto>> GetAllImprovementProjectForTableDropdown();
		
    }
}