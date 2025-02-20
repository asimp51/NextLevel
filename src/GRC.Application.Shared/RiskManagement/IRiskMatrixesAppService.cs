using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;


namespace GRC.RiskManagement
{
    public interface IRiskMatrixesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetRiskMatrixForViewDto>> GetAll(GetAllRiskMatrixesInput input);
        Task<PagedResultDto<GetRiskMatrixForViewDto>> GetAllAppetite(GetAllRiskMatrixesInput input);
        Task<GetRiskMatrixForViewDto> GetRiskMatrixForView(int id);

		Task<GetRiskMatrixForEditOutput> GetRiskMatrixForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditRiskMatrixDto input);
        Task<object> UpdateStatus(CreateOrEditRiskMatrixDto input);

        Task Delete(EntityDto input);

		Task<FileDto> GetRiskMatrixesToExcel(GetAllRiskMatrixesForExcelInput input);

		
    }
}