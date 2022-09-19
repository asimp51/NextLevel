using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.ObjectiveManagement
{
    public interface IObjectivesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetObjectiveForViewDto>> GetAll(GetAllObjectivesInput input);

		Task<GetObjectiveForEditOutput> GetObjectiveForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditObjectiveDto input);

		Task Update(CreateOrEditObjectiveDto input);

		Task<List<dynamic>> UserListWithDepartment();

		Task<object> GetAllObjective(Hierarchy input);

		Task<GetObjectiveForViewDto> LinkedObjective(int?[] id);
		Task<GetObjectiveForViewDto> GetObjective(int? id);
		Task<GetObjectiveForViewDto> GetObjective();


		Task Delete(EntityDto input);

		Task<FileDto> GetObjectivesToExcel(GetAllObjectivesForExcelInput input);

		
		Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllObjectiveLevelForTableDropdown();

		Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllCorporateObjectiveForTableDropdown();

		Task<List<ObjectiveOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();

		Task<List<ObjectiveUserLookupTableDto>> GetAllUserForTableDropdownByDepartment(long Id);

		Task<List<ObjectiveUserLookupTableDto>> GetAllUserForTableDropdown();
		
		Task<List<ObjectiveTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown();

		Task<dynamic> ByObjectiveDepartmentCount();

		Task<dynamic> ByObjectiveLevelCount();

	}
}