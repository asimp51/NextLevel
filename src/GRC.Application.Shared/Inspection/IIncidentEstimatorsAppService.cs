using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IIncidentEstimatorsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentEstimatorForViewDto>> GetAll(GetAllIncidentEstimatorsInput input);

        Task<GetIncidentEstimatorForViewDto> GetIncidentEstimatorForView(int id);

		Task<GetIncidentEstimatorForEditOutput> GetIncidentEstimatorForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentEstimatorDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentEstimatorsToExcel(GetAllIncidentEstimatorsForExcelInput input);

		
    }
}