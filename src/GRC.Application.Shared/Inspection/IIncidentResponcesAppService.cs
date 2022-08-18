using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.Inspection
{
    public interface IIncidentResponcesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentResponceForViewDto>> GetAll(GetAllIncidentResponcesInput input);

        Task<GetIncidentResponceForViewDto> GetIncidentResponceForView(int id);

		Task<GetIncidentResponceForEditOutput> GetIncidentResponceForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentResponceDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentResponcesToExcel(GetAllIncidentResponcesForExcelInput input);

		
		Task<List<IncidentResponceUserLookupTableDto>> GetAllUserForTableDropdown();
		
		Task<List<IncidentResponceIncidentLookupTableDto>> GetAllIncidentForTableDropdown();
		
    }
}