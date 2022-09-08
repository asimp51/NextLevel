using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.RiskManagement
{
    public interface IRiskControlsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetRiskControlForViewDto>> GetAll(GetAllRiskControlsInput input);

        Task<GetRiskControlForViewDto> GetRiskControlForView(int id);

		Task<GetRiskControlForEditOutput> GetRiskControlForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditRiskControlDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetRiskControlsToExcel(GetAllRiskControlsForExcelInput input);

		
		Task<List<RiskControlRiskHazardLookupTableDto>> GetAllRiskHazardForTableDropdown();
		
    }
}