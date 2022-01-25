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
    public interface IIncidentInjuryTreatmentsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentInjuryTreatmentForViewDto>> GetAll(GetAllIncidentInjuryTreatmentsInput input);

        Task<GetIncidentInjuryTreatmentForViewDto> GetIncidentInjuryTreatmentForView(int id);

		Task<GetIncidentInjuryTreatmentForEditOutput> GetIncidentInjuryTreatmentForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentInjuryTreatmentDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentInjuryTreatmentsToExcel(GetAllIncidentInjuryTreatmentsForExcelInput input);

		
		Task<List<IncidentInjuryTreatmentIncidentInjuryLookupTableDto>> GetAllIncidentInjuryForTableDropdown();
		
		Task<List<IncidentInjuryTreatmentIncidentTreatmentLookupTableDto>> GetAllIncidentTreatmentForTableDropdown();
		
    }
}