using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Improvement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using GRC.LookUps.Dtos;

namespace GRC.Improvement
{
    public interface IImprovementProjectsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetImprovementProjectForViewDto>> GetAll(GetAllImprovementProjectsInput input);

        Task<GetImprovementProjectForViewDto> GetImprovementProjectForView(int id);

		Task<GetImprovementProjectForEditOutput> GetImprovementProjectForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditImprovementProjectDto input);
		Task UpdateIsApprove(EntityDto input);
		Task<List<dynamic>> UserListWithDepartment();



		Task Delete(EntityDto input);

		Task<FileDto> GetImprovementProjectsToExcel(GetAllImprovementProjectsForExcelInput input);

		
		Task<List<ImprovementProjectTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown();
		
		Task<List<ImprovementProjectUserLookupTableDto>> GetAllUserForTableDropdown();
		
		Task<List<ImprovementProjectOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
		
		Task<List<ImprovementProjectProjectTypeLookupTableDto>> GetAllProjectTypeForTableDropdown();
		
		Task<List<ImprovementProjectProjectSubTypeLookupTableDto>> GetAllProjectSubTypeForTableDropdown();
		Task<List<GoalDto>> GetAllGoalForTableDropdown();
		Task<List<RequiredResouseDto>> GetAllRequiredResouseForTableDropdown();


	}
}