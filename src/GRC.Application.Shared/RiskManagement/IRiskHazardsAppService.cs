using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;



namespace GRC.RiskManagement
{
    public interface IRiskHazardsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetRiskHazardForViewDto>> GetAll(GetAllRiskHazardsInput input);

        Task<GetRiskHazardForViewDto> GetRiskHazardForView(int id);

		Task<GetRiskHazardForEditOutput> GetRiskHazardForEdit(EntityDto input);
		Task<RiskHazardDto> GetRiskHazardReport(int Id);

		Task<GetRiskHazardForEditOutput> GetAllRiskHazard(EntityDto input);

		
		Task CreateOrEdit(CreateOrEditRiskHazardDto input);
		Task Update(CreateOrEditRiskHazardDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetRiskHazardsToExcel(GetAllRiskHazardsForExcelInput input);

		Task<List<dynamic>> UserListWithDepartment();

		Task<List<RiskHazardRiskImpactLookupTableDto>> GetAllRiskImpactForTableDropdown();
        Task<List<RiskHazardRiskImpactLookupTableDto>> GetAllChangeReason();

        Task<List<RiskHazardRiskTypeLookupTableDto>> GetAllRiskTypeForTableDropdown();

		Task<List<RiskHazardRiskTypeLookupTableDto>> GetAllMatrixDropdown();

		//Task<List<RiskHazardRiskActivityLookupTableDto>> GetAllRiskActivityForTableDropdown();

	}
}