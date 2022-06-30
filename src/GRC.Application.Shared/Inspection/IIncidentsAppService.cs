using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.Inspection
{
    public interface IIncidentsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentForViewDto>> GetAll(GetAllIncidentsInput input);

        Task<GetIncidentForViewDto> GetIncidentForView(int id);

		Task<GetIncidentForEditOutput> GetIncidentForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditIncidentDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentsToExcel(GetAllIncidentsForExcelInput input);

		Task<List<dynamic>> UserListWithDepartment();

		Task<List<IncidentUserLookupTableDto>> GetAllUserForTableDropdown();
		
		Task<List<IncidentIncidentCategoryLookupTableDto>> GetAllIncidentCategoryForTableDropdown();
		
		Task<List<IncidentIncidentSubCategoryLookupTableDto>> GetAllIncidentSubCategoryForTableDropdown(int id);
		
		Task<List<IncidentIncidentAnalysisLookupTableDto>> GetAllIncidentAnalysisForTableDropdown();
		
		Task<List<IncidentIncidentTreatmentLookupTableDto>> GetAllIncidentTreatmentForTableDropdown();
		
		Task<List<IncidentOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
		
		Task<List<IncidentIncidentUnsafeConditionLookupTableDto>> GetAllIncidentUnsafeConditionForTableDropdown();
		Task<List<IncidentIncidentUnsafeConditionLookupTableDto>> GetAllEnvironmentConditionForTableDropdown();

		Task<List<IncidentIncidentUnsafePeopleLookupTableDto>> GetAllIncidentUnsafePeopleForTableDropdown();
		
		Task<List<IncidentIncidentPreventionLookupTableDto>> GetAllIncidentPreventionForTableDropdown();
	}
}