using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.Inspection
{
    public interface IIncidentOtherCostsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentOtherCostForViewDto>> GetAll(GetAllIncidentOtherCostsInput input);

        Task<GetIncidentOtherCostForViewDto> GetIncidentOtherCostForView(int id);

		Task<GetIncidentOtherCostForEditOutput> GetIncidentOtherCostForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentOtherCostDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentOtherCostsToExcel(GetAllIncidentOtherCostsForExcelInput input);

		
		Task<List<IncidentOtherCostIncidentCostHeadLookupTableDto>> GetAllIncidentCostHeadForTableDropdown();
		
    }
}