using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.Inspection
{
    public interface IIncidendSubCostsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidendSubCostForViewDto>> GetAll(GetAllIncidendSubCostsInput input);

        Task<GetIncidendSubCostForViewDto> GetIncidendSubCostForView(int id);

		Task<GetIncidendSubCostForEditOutput> GetIncidendSubCostForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidendSubCostDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidendSubCostsToExcel(GetAllIncidendSubCostsForExcelInput input);

		
		Task<List<IncidendSubCostIncidentCostHeadLookupTableDto>> GetAllIncidentCostHeadForTableDropdown();
		
    }
}