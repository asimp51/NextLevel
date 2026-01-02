using System.Collections.Generic;

namespace GRC.RiskManagement.Dtos
{
    /// <summary>
    /// Complete audit trail for Enterprise Risk Gateway escalation workflow
    /// </summary>
    public class ERGatewayAuditTrailDto
    {
        /// <summary>
        /// Current status: "Pending", "Escalated", "Approved", "Rejected", "De-escalated"
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// List of all audit entries in chronological order
        /// </summary>
        public List<ERGatewayAuditEntryDto> AuditTrail { get; set; }

        public ERGatewayAuditTrailDto()
        {
            AuditTrail = new List<ERGatewayAuditEntryDto>();
            Status = "Pending";
        }
    }
}
