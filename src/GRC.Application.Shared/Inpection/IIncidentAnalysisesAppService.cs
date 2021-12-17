using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inpection.Dtos;
using GRC.Dto;


namespace GRC.Inpection
{
    public interface IIncidentAnalysisesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentAnalysisForViewDto>> GetAll(GetAllIncidentAnalysisesInput input);

        Task<GetIncidentAnalysisForViewDto> GetIncidentAnalysisForView(int id);

		Task<GetIncidentAnalysisForEditOutput> GetIncidentAnalysisForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentAnalysisDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentAnalysisesToExcel(GetAllIncidentAnalysisesForExcelInput input);

		
    }
}