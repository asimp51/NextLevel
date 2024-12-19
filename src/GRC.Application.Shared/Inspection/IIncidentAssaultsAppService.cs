using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Inspection
{
    public interface IIncidentAssaultsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentAssaultForViewDto>> GetAll(GetAllIncidentAssaultsInput input);

        Task<GetIncidentAssaultForViewDto> GetIncidentAssaultForView(int id);

		Task<GetIncidentAssaultForEditOutput> GetIncidentAssaultForEdit(EntityDto input);
        Task<List<CreateOrEditIncidentAssaultDto>> GetAssaults(int incidentId);


        Task CreateOrEdit(CreateOrEditIncidentAssaultDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentAssaultsToExcel(GetAllIncidentAssaultsForExcelInput input);

		Task<List<IncidentAssaultUserLookupTableDto>> GetAllUserForTableDropdown();

		Task<IEnumerable<SelectListItem>> UserListWithDepartment();

		Task<List<IncidentAssaultOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
		
		Task<List<IncidentAssaultIncidentLookupTableDto>> GetAllIncidentForTableDropdown();
		
    }
}