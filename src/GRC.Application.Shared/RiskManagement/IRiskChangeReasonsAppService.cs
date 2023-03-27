using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;


namespace GRC.RiskManagement
{
    public interface IRiskChangeReasonsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetRiskChangeReasonForViewDto>> GetAll(GetAllRiskChangeReasonsInput input);

        Task<GetRiskChangeReasonForViewDto> GetRiskChangeReasonForView(int id);

		Task<GetRiskChangeReasonForEditOutput> GetRiskChangeReasonForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditRiskChangeReasonDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetRiskChangeReasonsToExcel(GetAllRiskChangeReasonsForExcelInput input);

		
    }
}