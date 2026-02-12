using Abp.Authorization;
using Abp.Localization;
using Abp.Notifications;
using GRC.Authorization;

namespace GRC.Notifications
{
    public class AppNotificationProvider : NotificationProvider
    {
        public override void SetNotifications(INotificationDefinitionContext context)
        {
            // Administration
            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.NewUserRegistered,
                    displayName: L("NewUserRegisteredNotificationDefinition"),
                    permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Users)
                    )
                );

            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.NewTenantRegistered,
                    displayName: L("NewTenantRegisteredNotificationDefinition"),
                    permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Tenants)
                    )
                );

            // Task Management
            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.TaskAssigned,
                    displayName: L("TaskAssignedNotificationDefinition"),
                    description: L("TaskAssignedNotificationDescription")
                    )
                );

            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.TaskCompleted,
                    displayName: L("TaskCompletedNotificationDefinition"),
                    description: L("TaskCompletedNotificationDescription")
                    )
                );

            // Document Management & Workflow
            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.DocumentApproval,
                    displayName: L("DocumentApprovalNotificationDefinition"),
                    description: L("DocumentApprovalNotificationDescription")
                    )
                );

            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.DocumentRejected,
                    displayName: L("DocumentRejectedNotificationDefinition"),
                    description: L("DocumentRejectedNotificationDescription")
                    )
                );

            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.DocumentOverdue,
                    displayName: L("DocumentOverdueNotificationDefinition"),
                    description: L("DocumentOverdueNotificationDescription")
                    )
                );

            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.WorkflowApproval,
                    displayName: L("WorkflowApprovalNotificationDefinition"),
                    description: L("WorkflowApprovalNotificationDescription")
                    )
                );

            // Corrective Actions (CAR)
            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.CorrectiveActionAssigned,
                    displayName: L("CorrectiveActionAssignedNotificationDefinition"),
                    description: L("CorrectiveActionAssignedNotificationDescription")
                    )
                );

            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.CorrectiveActionStatusChanged,
                    displayName: L("CorrectiveActionStatusChangedNotificationDefinition"),
                    description: L("CorrectiveActionStatusChangedNotificationDescription")
                    )
                );

            // Incidents & Inspections
            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.IncidentReported,
                    displayName: L("IncidentReportedNotificationDefinition"),
                    description: L("IncidentReportedNotificationDescription")
                    )
                );

            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.InspectionNotification,
                    displayName: L("InspectionNotificationDefinition"),
                    description: L("InspectionNotificationDescription")
                    )
                );

            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.ExternalInspection,
                    displayName: L("ExternalInspectionNotificationDefinition"),
                    description: L("ExternalInspectionNotificationDescription")
                    )
                );

            // Internal Audit
            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.AuditScheduled,
                    displayName: L("AuditScheduledNotificationDefinition"),
                    description: L("AuditScheduledNotificationDescription")
                    )
                );

            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.AuditOverdue,
                    displayName: L("AuditOverdueNotificationDefinition"),
                    description: L("AuditOverdueNotificationDescription")
                    )
                );

            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.AuditCommunication,
                    displayName: L("AuditCommunicationNotificationDefinition"),
                    description: L("AuditCommunicationNotificationDescription")
                    )
                );

            // Risk Management
            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.RiskOverdue,
                    displayName: L("RiskOverdueNotificationDefinition"),
                    description: L("RiskOverdueNotificationDescription")
                    )
                );

            // KPI Management
            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.KPIAlert,
                    displayName: L("KPIAlertNotificationDefinition"),
                    description: L("KPIAlertNotificationDescription")
                    )
                );

            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.KPITargetBreach,
                    displayName: L("KPITargetBreachNotificationDefinition"),
                    description: L("KPITargetBreachNotificationDescription")
                    )
                );

            // Objective Management
            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.ObjectiveDueDate,
                    displayName: L("ObjectiveDueDateNotificationDefinition"),
                    description: L("ObjectiveDueDateNotificationDescription")
                    )
                );

            // MOC
            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.MOCWorkflow,
                    displayName: L("MOCWorkflowNotificationDefinition"),
                    description: L("MOCWorkflowNotificationDescription")
                    )
                );

            // Meeting Management
            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.MeetingScheduled,
                    displayName: L("MeetingScheduledNotificationDefinition"),
                    description: L("MeetingScheduledNotificationDescription")
                    )
                );

            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.MeetingCancelled,
                    displayName: L("MeetingCancelledNotificationDefinition"),
                    description: L("MeetingCancelledNotificationDescription")
                    )
                );

            // Application Reminders
            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.ApplicationReminder,
                    displayName: L("ApplicationReminderNotificationDefinition"),
                    description: L("ApplicationReminderNotificationDescription")
                    )
                );

            // Tenant Subscription
            context.Manager.Add(
                new NotificationDefinition(
                    AppNotificationNames.TenantSubscriptionExpiring,
                    displayName: L("TenantSubscriptionExpiringNotificationDefinition"),
                    description: L("TenantSubscriptionExpiringNotificationDescription"),
                    permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration)
                    )
                );
        }

        private static ILocalizableString L(string name)
        {
            return new LocalizableString(name, GRCConsts.LocalizationSourceName);
        }
    }
}
