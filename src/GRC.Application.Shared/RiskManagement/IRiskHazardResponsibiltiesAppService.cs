using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.RiskManagement
{
    public interface IRiskHazardResponsibiltiesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetRiskHazardResponsibiltyForViewDto>> GetAll(GetAllRiskHazardResponsibiltiesInput input);

        Task<GetRiskHazardResponsibiltyForViewDto> GetRiskHazardResponsibiltyForView(int id);

		Task<GetRiskHazardResponsibiltyForEditOutput> GetRiskHazardResponsibiltyForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditRiskHazardResponsibiltyDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetRiskHazardResponsibiltiesToExcel(GetAllRiskHazardResponsibiltiesForExcelInput input);

		
		Task<List<RiskHazardResponsibiltyRiskHazardLookupTableDto>> GetAllRiskHazardForTableDropdown();
		
		Task<List<RiskHazardResponsibiltyUserLookupTableDto>> GetAllUserForTableDropdown();
		
    }
}