using System;
using Abp.Application.Services.Dto;

namespace GRC.WorkManagement.Dtos
{
    /// <summary>
    /// Activity history entry for tracking document lifecycle events
    /// Uses ASP.NET Zero's built-in audit logging system
    /// </summary>
    public class ActivityHistoryDto : EntityDto<long>
    {
        /// <summary>
        /// When the activity occurred
        /// </summary>
        public DateTime ActivityDate { get; set; }

        /// <summary>
        /// User who performed the activity
        /// </summary>
        public long? UserId { get; set; }

        /// <summary>
        /// User's full name
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Activity type: DocumentCreated, DocumentUpdated, WorkflowApproved,
        /// WorkflowRejected, DocumentAcknowledged, DocumentReviewed, DocumentSigned,
        /// ReminderAdded, StatusChanged, etc.
        /// </summary>
        public string ActivityType { get; set; }

        /// <summary>
        /// FontAwesome icon class for display (e.g., "fa-file-upload", "fa-check", "fa-times")
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// Bootstrap color class for display (e.g., "success", "danger", "info", "warning")
        /// </summary>
        public string ColorClass { get; set; }

        /// <summary>
        /// Activity description/message for display
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Additional details (comments, notes, change details)
        /// </summary>
        public string Details { get; set; }

        /// <summary>
        /// Old value (for property change tracking)
        /// </summary>
        public string OldValue { get; set; }

        /// <summary>
        /// New value (for property change tracking)
        /// </summary>
        public string NewValue { get; set; }

        /// <summary>
        /// Stage number for workflow activities (custom workflow FlowType=3)
        /// </summary>
        public int? StageNumber { get; set; }

        /// <summary>
        /// Stage name for workflow activities (custom workflow FlowType=3)
        /// </summary>
        public string StageName { get; set; }

        /// <summary>
        /// Workflow status: 1=Approved, 2=Rejected
        /// </summary>
        public int? WorkflowStatus { get; set; }
    }
}
