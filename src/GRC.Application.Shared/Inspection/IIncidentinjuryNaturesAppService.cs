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
    public interface IIncidentinjuryNaturesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentinjuryNatureForViewDto>> GetAll(GetAllIncidentinjuryNaturesInput input);

        Task<GetIncidentinjuryNatureForViewDto> GetIncidentinjuryNatureForView(int id);

		Task<GetIncidentinjuryNatureForEditOutput> GetIncidentinjuryNatureForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentinjuryNatureDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentinjuryNaturesToExcel(GetAllIncidentinjuryNaturesForExcelInput input);

		
		Task<List<IncidentinjuryNatureInjuryNatureLookupTableDto>> GetAllInjuryNatureForTableDropdown();
		
		Task<List<IncidentinjuryNatureIncidentInjuryLookupTableDto>> GetAllIncidentInjuryForTableDropdown();
		
    }
}