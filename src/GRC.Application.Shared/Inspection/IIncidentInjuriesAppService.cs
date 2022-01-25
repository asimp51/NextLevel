using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.Inspection
{
    public interface IIncidentInjuriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentInjuryForViewDto>> GetAll(GetAllIncidentInjuriesInput input);

        Task<GetIncidentInjuryForViewDto> GetIncidentInjuryForView(int id);

		Task<GetIncidentInjuryForEditOutput> GetIncidentInjuryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentInjuryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentInjuriesToExcel(GetAllIncidentInjuriesForExcelInput input);

		
		Task<List<IncidentInjuryUserLookupTableDto>> GetAllUserForTableDropdown();
		
		Task<List<IncidentInjuryOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
		
		Task<List<IncidentInjuryLTDesignationLookupTableDto>> GetAllLTDesignationForTableDropdown();
		
		Task<List<IncidentInjuryBodyPartLookupTableDto>> GetAllBodyPartForTableDropdown();
		
		Task<List<IncidentInjuryInjuryNatureLookupTableDto>> GetAllInjuryNatureForTableDropdown();
		
		Task<List<IncidentInjuryIncidentTreatmentLookupTableDto>> GetAllIncidentTreatmentForTableDropdown();
		
		Task<List<IncidentInjuryInjuryClassificationLookupTableDto>> GetAllInjuryClassificationForTableDropdown();
		
		Task<List<IncidentInjuryIncidentLookupTableDto>> GetAllIncidentForTableDropdown();
		
    }
}