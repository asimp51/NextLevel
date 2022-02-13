using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.CAR.Dtos;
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
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.CAR
{
    public interface ICorrectiveActionsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetCorrectiveActionForViewDto>> GetAll(GetAllCorrectiveActionsInput input);

        Task<GetCorrectiveActionForViewDto> GetCorrectiveActionForView(int id);

		Task<GetCorrectiveActionForEditOutput> GetCorrectiveActionForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditCorrectiveActionDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetCorrectiveActionsToExcel(GetAllCorrectiveActionsForExcelInput input);

		
		Task<List<CorrectiveActionNCSourceLookupTableDto>> GetAllNCSourceForTableDropdown();
		
		Task<List<CorrectiveActionInternalAuditScheduleLookupTableDto>> GetAllInternalAuditScheduleForTableDropdown();
		
		Task<List<CorrectiveActionOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
		
		Task<List<CorrectiveActionDocumentManagementLookupTableDto>> GetAllDocumentManagementForTableDropdown();
		
		Task<List<dynamic>> GetAllUserForTableDropdown();
		Task<List<CorrectiveActionUserLookupTableDto>> GetAllUserWithoutForTableDropdown();

		Task<List<CorrectiveActionUserLookupTableDto>> GetAllFindingDropdown(int id);


		Task<dynamic> CARByDepartmentChart();
		Task<dynamic> CARChartYTD();
		Task<dynamic> CARCountByStatus();
		Task<dynamic> ByCARCategoryChart();
		Task<dynamic> ByCARSourceChart();
		Task<dynamic> ByCARCountBySource();

		Task<dynamic> CARStatusByDepartmentChart();

		Task<dynamic> CARCategoryByDepartmentChart();


	}
}