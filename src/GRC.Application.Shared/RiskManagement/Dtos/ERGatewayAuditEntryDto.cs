using System;

namespace GRC.RiskManagement.Dtos
{
    /// <summary>
    /// Represents a single audit entry in the Enterprise Risk Gateway approval workflow
    /// </summary>
    public class ERGatewayAuditEntryDto
    {
        /// <summary>
        /// User ID who performed the action
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// User name who performed the action
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Action performed: "Saved", "Escalated", "Approved", "Rejected", "De-escalated"
        /// </summary>
        public string Action { get; set; }

        /// <summary>
        /// Timestamp when the action was performed
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Optional comments provided by the user
        /// </summary>
        public string Comments { get; set; }
    }
}
