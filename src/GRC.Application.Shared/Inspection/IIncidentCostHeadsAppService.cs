using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IIncidentCostHeadsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentCostHeadForViewDto>> GetAll(GetAllIncidentCostHeadsInput input);

        Task<GetIncidentCostHeadForViewDto> GetIncidentCostHeadForView(int id);

		Task<GetIncidentCostHeadForEditOutput> GetIncidentCostHeadForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentCostHeadDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentCostHeadsToExcel(GetAllIncidentCostHeadsForExcelInput input);

		
    }
}