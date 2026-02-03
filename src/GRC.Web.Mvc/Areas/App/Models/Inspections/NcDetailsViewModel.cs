using System;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.Inspections
{
    public class NcDetailsViewModel
    {
        public int InspectionId { get; set; }
        public string InspectionTitle { get; set; }
        public string NcId { get; set; }
        public string NcTitle { get; set; }  // NC Title (editable)
        public string NcDescription { get; set; }  // NC Description (editable)
        public int NcStatus { get; set; }
        public string NcStatusText { get; set; }

        // Question Info (read-only)
        public string QuestionId { get; set; }
        public string QuestionText { get; set; }
        public string QuestionLocation { get; set; }

        // Reporting Info
        public string ReportedBy { get; set; }
        public DateTime ReportedAt { get; set; }

        // External Access Info
        public bool HasExternalAccess { get; set; }
        public string VendorName { get; set; }
        public string VendorEmail { get; set; }
        public string ExternalMessage { get; set; }
        public DateTime? ExternalDueDate { get; set; }
        public DateTime? ExternalSentAt { get; set; }
        public DateTime? ExternalExpiresAt { get; set; }

        // Internal Access Info
        public bool HasInternalAccess { get; set; }
        public List<string> AssignedUserIds { get; set; } = new List<string>();
        public List<string> AssignedUserNames { get; set; } = new List<string>();
        public string InternalMessage { get; set; }
        public DateTime? InternalDueDate { get; set; }
        public DateTime? InternalSentAt { get; set; }

        // Current User Access
        public bool IsCurrentUserAssigned { get; set; }
        public bool CanReviewEvidence { get; set; } // True if assigned or has admin permission

        // Root Cause
        public bool RequiresRootCause { get; set; }
        public string RootCauseStatus { get; set; }
        public string ImmediateCause { get; set; }
        public string UnderlyingCause { get; set; }
        public string CorrectiveAction { get; set; }
        public string PreventiveAction { get; set; }

        // Helper properties
        public string NcStatusCssClass => NcStatus switch
        {
            1 => "warning",   // Open
            2 => "info",      // In Progress
            3 => "success",   // Closed
            _ => "secondary"
        };
    }
}
