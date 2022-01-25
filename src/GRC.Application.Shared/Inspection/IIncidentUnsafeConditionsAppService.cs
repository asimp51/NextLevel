using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IIncidentUnsafeConditionsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentUnsafeConditionForViewDto>> GetAll(GetAllIncidentUnsafeConditionsInput input);

        Task<GetIncidentUnsafeConditionForViewDto> GetIncidentUnsafeConditionForView(int id);

		Task<GetIncidentUnsafeConditionForEditOutput> GetIncidentUnsafeConditionForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentUnsafeConditionDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentUnsafeConditionsToExcel(GetAllIncidentUnsafeConditionsForExcelInput input);

		
    }
}