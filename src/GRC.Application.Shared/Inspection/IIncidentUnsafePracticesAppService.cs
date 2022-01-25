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
    public interface IIncidentUnsafePracticesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentUnsafePracticeForViewDto>> GetAll(GetAllIncidentUnsafePracticesInput input);

        Task<GetIncidentUnsafePracticeForViewDto> GetIncidentUnsafePracticeForView(int id);

		Task<GetIncidentUnsafePracticeForEditOutput> GetIncidentUnsafePracticeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentUnsafePracticeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentUnsafePracticesToExcel(GetAllIncidentUnsafePracticesForExcelInput input);

		
		Task<List<IncidentUnsafePracticeIncidentLookupTableDto>> GetAllIncidentForTableDropdown();
		
		Task<List<IncidentUnsafePracticeIncidentUnsafePeopleLookupTableDto>> GetAllIncidentUnsafePeopleForTableDropdown();
		
    }
}