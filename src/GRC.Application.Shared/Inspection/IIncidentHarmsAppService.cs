using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IIncidentHarmsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentHarmForViewDto>> GetAll(GetAllIncidentHarmsInput input);

        Task<GetIncidentHarmForViewDto> GetIncidentHarmForView(int id);

		Task<GetIncidentHarmForEditOutput> GetIncidentHarmForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentHarmDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentHarmsToExcel(GetAllIncidentHarmsForExcelInput input);

		
		Task<PagedResultDto<IncidentHarmIncidentLookupTableDto>> GetAllIncidentForLookupTable(GetAllForLookupTableInput input);
		
    }
}