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
    public interface IIncidentUnsafeWorkplacesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentUnsafeWorkplaceForViewDto>> GetAll(GetAllIncidentUnsafeWorkplacesInput input);

        Task<GetIncidentUnsafeWorkplaceForViewDto> GetIncidentUnsafeWorkplaceForView(int id);

		Task<GetIncidentUnsafeWorkplaceForEditOutput> GetIncidentUnsafeWorkplaceForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentUnsafeWorkplaceDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentUnsafeWorkplacesToExcel(GetAllIncidentUnsafeWorkplacesForExcelInput input);

		
		Task<List<IncidentUnsafeWorkplaceIncidentLookupTableDto>> GetAllIncidentForTableDropdown();
		
		Task<List<IncidentUnsafeWorkplaceIncidentUnsafeConditionLookupTableDto>> GetAllIncidentUnsafeConditionForTableDropdown();
		
    }
}