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
		Task<ControlEffectivenessDto> GetMitigationForEffectiveness(int mitigationId);
		Task<ControlEffectivenessDto> GetControlForEffectiveness(int controlId);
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

		#region RiskVC Optimized Methods (New - Non-Breaking)

		/// <summary>
		/// Get complete risk data for VIEWING ONLY (read-only, faster with AsNoTracking)
		/// Use this when displaying data in modals, reports, dashboards, etc.
		/// Expected performance: 83% faster than separate queries (250ms → 30-50ms)
		/// </summary>
		/// <param name="riskId">Risk Hazard ID</param>
		/// <returns>Complete risk data with all related entities and lookup data</returns>
		Task<GetCompleteRiskDataOutput> GetCompleteRiskDataForView(int riskId);

		/// <summary>
		/// Get complete risk data for EDITING (tracked, can save changes)
		/// Use this when user will modify and save data
		/// </summary>
		/// <param name="riskId">Risk Hazard ID</param>
		/// <returns>Complete risk data with tracked entities for editing</returns>
		Task<GetCompleteRiskDataOutput> GetCompleteRiskDataForEdit(int riskId);

		/// <summary>
		/// Get all risk impacts for dropdown (cached for 1 hour)
		/// </summary>
		/// <returns>List of risk impacts</returns>
		Task<List<RiskHazardRiskImpactLookupTableDto>> GetCachedRiskImpacts();

		/// <summary>
		/// Get risk types filtered by activity (cached for 1 hour)
		/// </summary>
		/// <param name="activityId">Optional activity ID for filtering</param>
		/// <returns>List of risk types</returns>
		Task<List<RiskHazardRiskTypeLookupTableDto>> GetCachedRiskTypes(int? activityId);

		/// <summary>
		/// Get all participants/users for assignment dropdowns (cached for 1 hour)
		/// </summary>
		/// <returns>List of users with department information</returns>
		Task<List<RiskHazardResponsibiltyUserLookupTableDto>> GetCachedParticipants();

		/// <summary>
		/// Get all estimated loss value types for dropdown (cached for 1 hour)
		/// </summary>
		/// <returns>List of estimated loss value types</returns>
		Task<List<EstimatedLossValueLookupDto>> GetCachedEstimatedLossValues();

		#endregion

	}
}