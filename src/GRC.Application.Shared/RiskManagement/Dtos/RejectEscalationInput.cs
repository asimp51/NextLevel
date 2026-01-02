using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    /// <summary>
    /// Input DTO for rejecting an enterprise risk escalation
    /// PROVISION: UI will be implemented later
    /// </summary>
    public class RejectEscalationInput : EntityDto
    {
        /// <summary>
        /// Comments/reason for rejection
        /// </summary>
        public string Comments { get; set; }

        // TODO: Add authorization check - Who can reject? (Q2)
        // Permission check will be added later
    }
}
