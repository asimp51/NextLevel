using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.Inspection
{
    public interface IIncidentAssaultsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentAssaultForViewDto>> GetAll(GetAllIncidentAssaultsInput input);

        Task<GetIncidentAssaultForViewDto> GetIncidentAssaultForView(int id);

		Task<GetIncidentAssaultForEditOutput> GetIncidentAssaultForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentAssaultDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentAssaultsToExcel(GetAllIncidentAssaultsForExcelInput input);

		Task<List<IncidentAssaultUserLookupTableDto>> GetAllUserForTableDropdown();

		Task<List<dynamic>> UserListWithDepartment();

		Task<List<IncidentAssaultOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
		
		Task<List<IncidentAssaultIncidentLookupTableDto>> GetAllIncidentForTableDropdown();
		
    }
}