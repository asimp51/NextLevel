using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    /// <summary>
    /// Input DTO for approving an enterprise risk escalation
    /// PROVISION: UI will be implemented later
    /// </summary>
    public class ApproveEscalationInput : EntityDto
    {
        /// <summary>
        /// Comments for approval
        /// </summary>
        public string Comments { get; set; }

        // TODO: Add authorization check - Who can approve? (Q2)
        // Permission check will be added later
    }
}
