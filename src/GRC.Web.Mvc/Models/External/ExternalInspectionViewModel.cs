using System;

namespace GRC.Web.Models.External
{
    public class ExternalInspectionViewModel
    {
        public string AccessToken { get; set; }
        public bool IsValid { get; set; }
        public bool IsExpired { get; set; }
        public string ErrorMessage { get; set; }

        // Inspection Info
        public int InspectionId { get; set; }
        public string InspectionTitle { get; set; }
        public string NcId { get; set; }
        public string NcDescription { get; set; }
        public string NcStatus { get; set; }

        // Vendor Info
        public string VendorName { get; set; }
        public DateTime? ExpiresAt { get; set; }

        // Features
        public bool RequiresRootCause { get; set; }

        // Root Cause Info (if exists)
        public string ImmediateCause { get; set; }
        public string UnderlyingCause { get; set; }
        public string CorrectiveAction { get; set; }
        public string PreventiveAction { get; set; }
        public string RootCauseStatus { get; set; }

        // Message from internal user
        public string Message { get; set; }
        public DateTime? DueDate { get; set; }

        // Question-level external access
        public bool IsQuestionLevel { get; set; }
        public string QuestionId { get; set; }
        public string QuestionText { get; set; }
        public int? VendorId { get; set; }

        // Logo for tenant
        public int? TenantId { get; set; }
        public int? LogoId { get; set; }
    }
}
