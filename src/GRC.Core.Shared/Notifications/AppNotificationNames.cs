namespace GRC.Notifications
{
    /// <summary>
    /// Constants for notification names used in this application.
    /// </summary>
    public static class AppNotificationNames
    {
        public const string SimpleMessage = "App.SimpleMessage";
        public const string WelcomeToTheApplication = "App.WelcomeToTheApplication";
        public const string NewUserRegistered = "App.NewUserRegistered";
        public const string NewTenantRegistered = "App.NewTenantRegistered";
        public const string GdprDataPrepared = "App.GdprDataPrepared";
        public const string TenantsMovedToEdition = "App.TenantsMovedToEdition";
        public const string DownloadInvalidImportUsers = "App.DownloadInvalidImportUsers";

        // Task Management (MRM/Todolist)
        public const string TaskAssigned = "App.TaskAssigned";
        public const string TaskCompleted = "App.TaskCompleted";
        public const string TaskReopened = "App.TaskReopened";

        // Document Management & Workflow Approval
        public const string DocumentApproval = "App.DocumentApproval";
        public const string DocumentRejected = "App.DocumentRejected";
        public const string DocumentOverdue = "App.DocumentOverdue";
        public const string WorkflowApproval = "App.WorkflowApproval";

        // Corrective Actions (CAR)
        public const string CorrectiveActionAssigned = "App.CorrectiveActionAssigned";
        public const string CorrectiveActionStatusChanged = "App.CorrectiveActionStatusChanged";

        // Incidents & Inspections
        public const string IncidentReported = "App.IncidentReported";
        public const string InspectionNotification = "App.InspectionNotification";
        public const string ExternalInspection = "App.ExternalInspection";

        // Internal Audit
        public const string AuditScheduled = "App.AuditScheduled";
        public const string AuditOverdue = "App.AuditOverdue";
        public const string AuditCommunication = "App.AuditCommunication";

        // Risk Management
        public const string RiskOverdue = "App.RiskOverdue";

        // KPI Management
        public const string KPIAlert = "App.KPIAlert";
        public const string KPITargetBreach = "App.KPITargetBreach";

        // Objective Management
        public const string ObjectiveDueDate = "App.ObjectiveDueDate";

        // MOC (Management of Change)
        public const string MOCWorkflow = "App.MOCWorkflow";

        // Meeting Management
        public const string MeetingScheduled = "App.MeetingScheduled";
        public const string MeetingCancelled = "App.MeetingCancelled";

        // Application Reminders
        public const string ApplicationReminder = "App.ApplicationReminder";

        // Project Sharing
        public const string ProjectShared = "App.ProjectShared";

        // Tenant Subscription
        public const string TenantSubscriptionExpiring = "App.TenantSubscriptionExpiring";
    }
}
