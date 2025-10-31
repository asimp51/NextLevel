using System.Collections.Generic;
using GRC.MRM.Dtos;

namespace GRC.RiskManagement.Dtos
{
    /// <summary>
    /// Complete risk data output DTO for RiskVC (Risk ViewComponent)
    /// This DTO consolidates all risk-related data into a single response to eliminate N+1 queries
    /// </summary>
    public class GetCompleteRiskDataOutput
    {
        #region Main Risk Data

        /// <summary>
        /// Main risk hazard information
        /// </summary>
        public CreateOrEditRiskHazardDto RiskHazard { get; set; }

        #endregion

        #region RiskPostMitigations (Separated by Type)

        /// <summary>
        /// Risk causes (RiskPostMitigations with Type = 1)
        /// </summary>
        public List<CreateOrEditRiskPostMitigationDto> Causes { get; set; }

        /// <summary>
        /// Risk consequences (RiskPostMitigations with Type = 2)
        /// </summary>
        public List<CreateOrEditRiskPostMitigationDto> Consequences { get; set; }

        /// <summary>
        /// Post-event mitigations (RiskPostMitigations with Type = 3)
        /// </summary>
        public List<CreateOrEditRiskPostMitigationDto> PostMitigations { get; set; }

        #endregion

        #region Related Lists

        /// <summary>
        /// Risk controls
        /// </summary>
        public List<CreateOrEditRiskControlDto> Controls { get; set; }

        /// <summary>
        /// Risk mitigations
        /// </summary>
        public List<CreateOrEditRiskMitigationDto> Mitigations { get; set; }

        /// <summary>
        /// Estimated loss values
        /// </summary>
        public List<EstimatedLossValueDto> ELVList { get; set; }

        #endregion

        #region Lookup Data (Cached for 1 hour)

        /// <summary>
        /// List of all risk impacts for dropdown
        /// </summary>
        public List<RiskHazardRiskImpactLookupTableDto> RiskImpactList { get; set; }

        /// <summary>
        /// List of risk types filtered by activity for dropdown
        /// </summary>
        public List<RiskHazardRiskTypeLookupTableDto> RiskTypeList { get; set; }

        /// <summary>
        /// List of participants/users for assignment dropdowns with all Employee fields
        /// </summary>
        public List<RiskHazardResponsibiltyUserLookupTableDto> Participants { get; set; }

        /// <summary>
        /// List of estimated loss value types for dropdown
        /// </summary>
        public List<EstimatedLossValueLookupDto> EstimatedLossValueList { get; set; }

        #endregion

        #region Display Names (From Related Entities)

        /// <summary>
        /// Display name of selected Risk Type
        /// </summary>
        public string RiskTypeTitle { get; set; }

        /// <summary>
        /// Display name of selected Risk Impact
        /// </summary>
        public string RiskImpactTitle { get; set; }

        /// <summary>
        /// Display name of selected Risk Activity
        /// </summary>
        public string RiskActivityActivity { get; set; }

        /// <summary>
        /// Tenant's currency symbol for ELV display
        /// </summary>
        public string Currency { get; set; }

        #endregion

        #region Statistics (Calculated)

        /// <summary>
        /// Calculated statistics for the risk
        /// </summary>
        public RiskStatistics Statistics { get; set; }

        #endregion
    }

    /// <summary>
    /// Calculated statistics for risk data
    /// </summary>
    public class RiskStatistics
    {
        /// <summary>
        /// Total number of identified causes
        /// </summary>
        public int TotalCauses { get; set; }

        /// <summary>
        /// Total number of identified consequences
        /// </summary>
        public int TotalConsequences { get; set; }

        /// <summary>
        /// Total number of controls in place
        /// </summary>
        public int TotalControls { get; set; }

        /// <summary>
        /// Total number of mitigations
        /// </summary>
        public int TotalMitigations { get; set; }

        /// <summary>
        /// Total number of post-event mitigations
        /// </summary>
        public int TotalPostMitigations { get; set; }

        /// <summary>
        /// Sum of all estimated loss values
        /// </summary>
        public decimal TotalEstimatedLoss { get; set; }

        /// <summary>
        /// Control effectiveness score (0-100)
        /// Calculated based on control adequacy and implementation status
        /// </summary>
        public decimal ControlEffectivenessScore { get; set; }
    }

    /// <summary>
    /// Lookup DTO for Estimated Loss Value types
    /// </summary>
    public class EstimatedLossValueLookupDto
    {
        public int Id { get; set; }
        public string DisplayName { get; set; }
    }
}
