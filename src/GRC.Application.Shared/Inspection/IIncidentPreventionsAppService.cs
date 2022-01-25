using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IIncidentPreventionsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentPreventionForViewDto>> GetAll(GetAllIncidentPreventionsInput input);

        Task<GetIncidentPreventionForViewDto> GetIncidentPreventionForView(int id);

		Task<GetIncidentPreventionForEditOutput> GetIncidentPreventionForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentPreventionDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentPreventionsToExcel(GetAllIncidentPreventionsForExcelInput input);

		
    }
}