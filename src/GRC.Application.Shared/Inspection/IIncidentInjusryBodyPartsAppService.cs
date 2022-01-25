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
    public interface IIncidentInjusryBodyPartsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentInjusryBodyPartForViewDto>> GetAll(GetAllIncidentInjusryBodyPartsInput input);

        Task<GetIncidentInjusryBodyPartForViewDto> GetIncidentInjusryBodyPartForView(int id);

		Task<GetIncidentInjusryBodyPartForEditOutput> GetIncidentInjusryBodyPartForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentInjusryBodyPartDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentInjusryBodyPartsToExcel(GetAllIncidentInjusryBodyPartsForExcelInput input);

		
		Task<List<IncidentInjusryBodyPartIncidentInjuryLookupTableDto>> GetAllIncidentInjuryForTableDropdown();
		
		Task<List<IncidentInjusryBodyPartBodyPartLookupTableDto>> GetAllBodyPartForTableDropdown();
		
    }
}