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
using System.Collections.Generic;


namespace GRC.ObjectiveManagement
{
    public interface IObjectivesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetObjectiveForViewDto>> GetAll(GetAllObjectivesInput input);

		Task<GetObjectiveForEditOutput> GetObjectiveForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditObjectiveDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetObjectivesToExcel(GetAllObjectivesForExcelInput input);

		
		Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllObjectiveLevelForTableDropdown();
		
		Task<List<ObjectiveOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
		
		Task<List<ObjectiveUserLookupTableDto>> GetAllUserForTableDropdown();
		
		Task<List<ObjectiveLTMonitoringFrequencyLookupTableDto>> GetAllLTMonitoringFrequencyForTableDropdown();
		
		Task<List<ObjectiveLTProcessLookupTableDto>> GetAllLTProcessForTableDropdown();
		
    }
}