using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    /// <summary>
    /// Input DTO for de-escalating an enterprise risk
    /// PROVISION: UI will be implemented later
    /// </summary>
    public class DeEscalateRiskInput : EntityDto
    {
        /// <summary>
        /// Reason/comments for de-escalation
        /// </summary>
        public string Comments { get; set; }

        // TODO: Add authorization check - Who can de-escalate? (Q1 & Q2)
        // Permission check will be added later
    }
}
