using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IIncidentClassificationsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentClassificationForViewDto>> GetAll(GetAllIncidentClassificationsInput input);

        Task<GetIncidentClassificationForViewDto> GetIncidentClassificationForView(int id);

		Task<GetIncidentClassificationForEditOutput> GetIncidentClassificationForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentClassificationDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentClassificationsToExcel(GetAllIncidentClassificationsForExcelInput input);

		
    }
}