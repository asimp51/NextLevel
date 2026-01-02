using System;

namespace GRC.RiskManagement.Dtos
{
    /// <summary>
    /// DTO for displaying escalated enterprise risks in the Enterprise Risks tab
    /// </summary>
    public class GetEnterpriseRiskForViewDto
    {
        /// <summary>
        /// Risk Hazard ID
        /// </summary>
        public int RiskHazardId { get; set; }

        /// <summary>
        /// Risk Type Name (from RiskType table)
        /// </summary>
        public string RiskTypeName { get; set; }

        /// <summary>
        /// Risk Owner Name (from User table via RiskOwnerId)
        /// </summary>
        public string OwnerName { get; set; }

        /// <summary>
        /// Date when risk was escalated (from ERJsonAuditWithApproval)
        /// </summary>
        public DateTime? EscalationDate { get; set; }

        /// <summary>
        /// Risk Description
        /// </summary>
        public string RiskDescription { get; set; }

        /// <summary>
        /// Current escalation status (from ERJsonAuditWithApproval)
        /// Values: "Escalated", "Approved", "Rejected", "De-escalated"
        /// </summary>
        public string EscalationStatus { get; set; }

        /// <summary>
        /// Organization Unit ID (for future filtering)
        /// </summary>
        public int? OrganizationUnitId { get; set; }

        /// <summary>
        /// Risk ID (from Risk table via RiskActivity)
        /// </summary>
        public int? RiskId { get; set; }

        /// <summary>
        /// Activity Name (from RiskActivity table)
        /// </summary>
        public string ActivityName { get; set; }
    }
}
