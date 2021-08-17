using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;


namespace GRC.RiskManagement
{
    public interface IRiskImpactsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetRiskImpactForViewDto>> GetAll(GetAllRiskImpactsInput input);

        Task<GetRiskImpactForViewDto> GetRiskImpactForView(int id);

		Task<GetRiskImpactForEditOutput> GetRiskImpactForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditRiskImpactDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetRiskImpactsToExcel(GetAllRiskImpactsForExcelInput input);

		
    }
}