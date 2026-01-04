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

		#region Enterprise Risk Gateway

		/// <summary>
		/// Updates Enterprise Risk Gateway assessment data for a risk hazard
		/// </summary>
		/// <param name="input">ER Gateway assessment data</param>
		Task UpdateEnterpriseRiskGateway(UpdateEnterpriseRiskGatewayInput input);

		/// <summary>
		/// Gets Enterprise Risk Gateway assessment data for a risk hazard
		/// </summary>
		/// <param name="input">Risk hazard ID</param>
		/// <returns>ER Gateway assessment data</returns>
		Task<GetEnterpriseRiskGatewayOutput> GetEnterpriseRiskGatewayData(EntityDto input);

		/// <summary>
		/// Escalates a risk to enterprise level and records audit trail
		/// </summary>
		/// <param name="input">Escalation data with comments</param>
		Task EscalateRisk(EscalateRiskInput input);

		/// <summary>
		/// Approves an enterprise risk escalation (PROVISION: UI will be implemented later)
		/// </summary>
		/// <param name="input">Approval data with comments</param>
		Task ApproveEscalation(ApproveEscalationInput input);

		/// <summary>
		/// Rejects an enterprise risk escalation (PROVISION: UI will be implemented later)
		/// </summary>
		/// <param name="input">Rejection data with comments</param>
		Task RejectEscalation(RejectEscalationInput input);

		/// <summary>
		/// De-escalates an enterprise risk (PROVISION: UI will be implemented later)
		/// </summary>
		/// <param name="input">De-escalation data with comments</param>
		Task DeEscalateRisk(DeEscalateRiskInput input);

		/// <summary>
		/// Gets the complete audit trail for Enterprise Risk Gateway escalation workflow
		/// </summary>
		/// <param name="input">Risk hazard ID</param>
		/// <returns>Audit trail with status and history</returns>
		Task<ERGatewayAuditTrailDto> GetERGatewayAuditTrail(EntityDto input);

		#endregion

		#region Risk Exposure Dashboard

		/// <summary>
		/// Get Category Exposure Heatmap for all risk categories
		/// Returns aggregated exposure data for dashboard display following Word Document specification
		/// </summary>
		/// <returns>List of CategoryExposureDto ordered by exposure score (highest first)</returns>
		Task<List<CategoryExposureDto>> GetCategoryExposureHeatmapAsync();

		/// <summary>
		/// Get exposure data for a single risk category
		/// </summary>
		/// <param name="riskTypeId">RiskType ID (category)</param>
		/// <returns>CategoryExposureDto with aggregated metrics</returns>
		Task<CategoryExposureDto> GetCategoryExposureAsync(int riskTypeId);

		/// <summary>
		/// Get detailed risk exposure for a specific risk type
		/// Returns individual risks filtered by RiskType with calculated exposure metrics
		/// </summary>
		/// <param name="riskTypeId">RiskType ID to filter by</param>
		/// <returns>List of RiskExposureDetailDto with individual risk metrics</returns>
		Task<List<RiskExposureDetailDto>> GetRiskExposureDetailByRiskTypeAsync(int riskTypeId);

		#endregion

	}
}