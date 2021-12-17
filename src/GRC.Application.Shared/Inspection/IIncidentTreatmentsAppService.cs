using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IIncidentTreatmentsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentTreatmentForViewDto>> GetAll(GetAllIncidentTreatmentsInput input);

        Task<GetIncidentTreatmentForViewDto> GetIncidentTreatmentForView(int id);

		Task<GetIncidentTreatmentForEditOutput> GetIncidentTreatmentForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentTreatmentDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentTreatmentsToExcel(GetAllIncidentTreatmentsForExcelInput input);

		
    }
}