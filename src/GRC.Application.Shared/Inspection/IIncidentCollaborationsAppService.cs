using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IIncidentCollaborationsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentCollaborationForViewDto>> GetAll(GetAllIncidentCollaborationsInput input);

        Task<GetIncidentCollaborationForViewDto> GetIncidentCollaborationForView(int id);

		Task<GetIncidentCollaborationForEditOutput> GetIncidentCollaborationForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentCollaborationDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentCollaborationsToExcel(GetAllIncidentCollaborationsForExcelInput input);

		
		Task<PagedResultDto<IncidentCollaborationIncidentLookupTableDto>> GetAllIncidentForLookupTable(GetAllForLookupTableInput input);
		
		Task<PagedResultDto<IncidentCollaborationUserLookupTableDto>> GetAllUserForLookupTable(GetAllForLookupTableInput input);
		
    }
}