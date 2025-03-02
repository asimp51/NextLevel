using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.RiskManagement
{
    public interface IRiskHazardsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetRiskHazardForViewDto>> GetAll(GetAllRiskHazardsInput input);
		Task<GetRiskHazardForEditOutput> GetRiskBowTie(int? id);
        Task<GetRiskHazardForEditOutput> GetRiskHazardForView(int id);
		Task<List<CreateOrEditRiskPostMitigationDto>> GetRiskPostMitigation(int RiskId, int Type);
		Task<List<CreateOrEditRiskMitigationDto>> GetRiskMitigation(int RiskId);
		Task<List<CreateOrEditRiskControlDto>> GetRiskControl(int RiskId);
        Task<GetRiskHazardForEditOutput> GetRiskHazardForEdit(EntityDto input);
		Task<RiskHazardDto> GetRiskHazardReport(int Id);

		Task<GetRiskHazardForEditOutput> GetAllRiskHazard(EntityDto input);

		
		Task CreateOrEdit(CreateOrEditRiskHazardDto input);
		Task Update(EditRiskHazardDto input);

        Task ApprovalFlow(ApprovalHistory Customdata);
		Task Rejected(ApprovalHistory Customdata);
        Task Approved(ApprovalHistory Customdata);

        Task Delete(EntityDto input);

		Task<FileDto> GetRiskHazardsToExcel(GetAllRiskHazardsForExcelInput input);

		Task<IEnumerable<Employee>> UserListWithDepartment();
        Task<List<RiskHazardRiskImpactLookupTableDto>> GetAllEstimatedLossValueForTableDropdown();

        Task<List<RiskHazardRiskImpactLookupTableDto>> GetAllRiskImpactForTableDropdown();
        Task<List<RiskHazardRiskImpactLookupTableDto>> GetAllChangeReason();

        Task<List<RiskHazardRiskTypeLookupTableDto>> GetAllRiskTypeForTableDropdown(int? Id);

		Task<List<RiskHazardRiskTypeLookupTableDto>> GetAllMatrixDropdown();

		//Task<List<RiskHazardRiskActivityLookupTableDto>> GetAllRiskActivityForTableDropdown();

	}
}