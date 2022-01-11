using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.Inspection
{
    public interface IIncidentCostsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentCostForViewDto>> GetAll(GetAllIncidentCostsInput input);

        Task<GetIncidentCostForViewDto> GetIncidentCostForView(int id);

		Task<GetIncidentCostForEditOutput> GetIncidentCostForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentCostDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentCostsToExcel(GetAllIncidentCostsForExcelInput input);

		
		Task<List<IncidentCostCountryLookupTableDto>> GetAllCountryForTableDropdown();
		
    }
}