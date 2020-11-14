using Abp.Application.Navigation;
using Abp.Authorization;
using Abp.Localization;
using GRC.Authorization;

namespace GRC.Web.Areas.App.Startup
{
    public class AppNavigationProvider : NavigationProvider
    {
        public const string MenuName = "App";

        public override void SetNavigation(INavigationProviderContext context)
        {
            var menu = context.Manager.Menus[MenuName] = new MenuDefinition(MenuName, new FixedLocalizableString("Main Menu"));

            menu
                .AddItem(new MenuItemDefinition(
                        AppPageNames.Host.Dashboard,
                        L("Dashboard"),
                        url: "App/HostDashboard",
                        icon: "flaticon-line-graph",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Host_Dashboard)
                    )
                )
.                AddItem(new MenuItemDefinition(
                        AppPageNames.Common.FollowUps,
                        L("FollowUps"),
                        url: "App/FollowUps",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_FollowUps)
                    )
                )
.                AddItem(new MenuItemDefinition(
                        AppPageNames.Common.ActionPlanResposibilities,
                        L("ActionPlanResposibilities"),
                        url: "App/ActionPlanResposibilities",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ActionPlanResposibilities)
                    )
                )
.                AddItem(new MenuItemDefinition(
                        AppPageNames.Common.ActionPlans,
                        L("ActionPlans"),
                        url: "App/ActionPlans",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ActionPlans)
                    )
                )
.                AddItem(new MenuItemDefinition(
                        AppPageNames.Common.Objectives,
                        L("Objectives"),
                        url: "App/Objectives",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Objectives)
                    )
                )
.                AddItem(new MenuItemDefinition(
                        AppPageNames.Common.LTMonitoringFrequencies,
                        L("LTMonitoringFrequencies"),
                        url: "App/LTMonitoringFrequencies",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_LTMonitoringFrequencies)
                    )
                )
.                AddItem(new MenuItemDefinition(
                        AppPageNames.Common.LTProcesses,
                        L("LTProcesses"),
                        url: "App/LTProcesses",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_LTProcesses)
                    )
                )
.                AddItem(new MenuItemDefinition(
                        AppPageNames.Common.ObjectiveLevels,
                        L("ObjectiveLevels"),
                        url: "App/ObjectiveLevels",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ObjectiveLevels)
                    )
                )
.                AddItem(new MenuItemDefinition(
                        AppPageNames.Common.DocumentChangeRights,
                        L("DocumentChangeRights"),
                        url: "App/DocumentChangeRights",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentChangeRights)
                    )
                )
.                AddItem(new MenuItemDefinition(
                        AppPageNames.Common.DocumentViewRights,
                        L("DocumentViewRights"),
                        url: "App/DocumentViewRights",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentViewRights)
                    )
                )
.                AddItem(new MenuItemDefinition(
                        AppPageNames.Common.DocumentManagements,
                        L("DocumentManagements"),
                        url: "App/DocumentManagements",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentManagements)
                    )
                )
.                AddItem(new MenuItemDefinition(
                        AppPageNames.Common.AgendaMinutes,
                        L("AgendaMinutes"),
                        url: "App/AgendaMinutes",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AgendaMinutes)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.DocumentFlowLines,
                        L("DocumentFlowLines"),
                        url: "App/DocumentFlowLines",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentFlowLines)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.DocumentManagementReviewers,
                        L("DocumentManagementReviewers"),
                        url: "App/DocumentManagementReviewers",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentManagementReviewers)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.DocumentManagements,
                        L("DocumentManagements"),
                        url: "App/DocumentManagements",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentManagements)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.AgendaTasks,
                        L("AgendaTasks"),
                        url: "App/AgendaTasks",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AgendaTasks)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.AgendaMinutes,
                        L("AgendaMinutes"),
                        url: "App/AgendaMinutes",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AgendaMinutes)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.ManagementReviewParticipants,
                        L("ManagementReviewParticipants"),
                        url: "App/ManagementReviewParticipants",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementReviewParticipants)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.ManagementReviewAgendas,
                        L("ManagementReviewAgendas"),
                        url: "App/ManagementReviewAgendas",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementReviewAgendas)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.ManagementReviews,
                        L("ManagementReviews"),
                        url: "App/ManagementReviews",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementReviews)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.ChecklistSubClauses,
                        L("ChecklistSubClauses"),
                        url: "App/ChecklistSubClauses",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ChecklistSubClauses)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.ManagementSystemTypes,
                        L("ManagementSystemTypes"),
                        url: "App/ManagementSystemTypes",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementSystemTypes)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.OrganizationProcesses,
                        L("OrganizationProcesses"),
                        url: "App/OrganizationProcesses",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_OrganizationProcesses)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.ChecklistQuestionOrganizationProcesses,
                        L("ChecklistQuestionOrganizationProcesses"),
                        url: "App/ChecklistQuestionOrganizationProcesses",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ChecklistQuestionOrganizationProcesses)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.ChecklistQuestions,
                        L("ChecklistQuestions"),
                        url: "App/ChecklistQuestions",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ChecklistQuestions)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.ChecklistMasters,
                        L("ChecklistMasters"),
                        url: "App/ChecklistMasters",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ChecklistMasters)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.DocumentManagements,
                        L("DocumentManagements"),
                        url: "App/DocumentManagements",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentManagements)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.DisposalMethods,
                        L("DisposalMethods"),
                        url: "App/DisposalMethods",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DisposalMethods)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.MediaTypes,
                        L("MediaTypes"),
                        url: "App/MediaTypes",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_MediaTypes)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.DocumentCategories,
                        L("DocumentCategories"),
                        url: "App/DocumentCategories",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentCategories)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.DocumentTypes,
                        L("DocumentTypes"),
                        url: "App/DocumentTypes",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentTypes)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.InternalAuditPlans,
                        L("InternalAuditPlans"),
                        url: "App/InternalAuditPlans",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditPlans)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.MeetingAgendas,
                        L("MeetingAgendas"),
                        url: "App/MeetingAgendas",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_MeetingAgendas)
                    )
                )
.AddItem(new MenuItemDefinition(
                    AppPageNames.Host.Tenants,
                    L("Tenants"),
                    url: "App/Tenants",
                    icon: "flaticon-list-3",
                    permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Tenants)
                    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Host.Editions,
                        L("Editions"),
                        url: "App/Editions",
                        icon: "flaticon-app",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Editions)
                    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Tenant.Dashboard,
                        L("Dashboard"),
                        url: "App/TenantDashboard",
                        icon: "flaticon-line-graph",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Tenant_Dashboard)
                    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Common.Administration,
                        L("Administration"),
                        icon: "flaticon-interface-8"
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.OrganizationUnits,
                            L("OrganizationUnits"),
                            url: "App/OrganizationUnits",
                            icon: "flaticon-map",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_OrganizationUnits)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.Roles,
                            L("Roles"),
                            url: "App/Roles",
                            icon: "flaticon-suitcase",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Roles)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.Users,
                            L("Users"),
                            url: "App/Users",
                            icon: "flaticon-users",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Users)
                        )
                    )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.LTMeetingTypes,
                        L("LTMeetingTypes"),
                        url: "App/LTMeetingTypes",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_LTMeetingTypes)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.LTAuditCriterias,
                        L("LTAuditCriterias"),
                        url: "App/LTAuditCriterias",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_LTAuditCriterias)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.LTAuditTypes,
                        L("LTAuditTypes"),
                        url: "App/LTAuditTypes",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_LTAuditTypes)
                    )
                )
.AddItem(new MenuItemDefinition(
                        AppPageNames.Common.LTDesignations,
                        L("LTDesignations"),
                        url: "App/LTDesignations",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_LTDesignations)
                    )
                )
.AddItem(new MenuItemDefinition(
                            AppPageNames.Common.Languages,
                            L("Languages"),
                            url: "App/Languages",
                            icon: "flaticon-tabs",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Languages)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.AuditLogs,
                            L("AuditLogs"),
                            url: "App/AuditLogs",
                            icon: "flaticon-folder-1",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_AuditLogs)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Host.Maintenance,
                            L("Maintenance"),
                            url: "App/Maintenance",
                            icon: "flaticon-lock",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Host_Maintenance)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Tenant.SubscriptionManagement,
                            L("Subscription"),
                            url: "App/SubscriptionManagement",
                            icon: "flaticon-refresh",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Tenant_SubscriptionManagement)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.UiCustomization,
                            L("VisualSettings"),
                            url: "App/UiCustomization",
                            icon: "flaticon-medical",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_UiCustomization)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.WebhookSubscriptions,
                            L("WebhookSubscriptions"),
                            url: "App/WebhookSubscription",
                            icon: "flaticon2-world",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_WebhookSubscription)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.DynamicEntityParameters,
                            L("DynamicParameters"),
                            icon: "flaticon-interface-8"
                        ).AddItem(new MenuItemDefinition(
                                AppPageNames.Common.DynamicParameters,
                                L("Definitions"),
                                url: "App/DynamicParameter",
                                icon: "flaticon-map",
                                permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_DynamicParameters)
                            )
                        )
                        .AddItem(new MenuItemDefinition(
                                AppPageNames.Common.EntityDynamicParameters,
                                L("EntityDynamicParameters"),
                                url: "App/EntityDynamicParameter",
                                icon: "flaticon-map",
                                permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_EntityDynamicParameters)
                            )
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Host.Settings,
                            L("Settings"),
                            url: "App/HostSettings",
                            icon: "flaticon-settings",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Host_Settings)
                        )
                    )
                    .AddItem(new MenuItemDefinition(
                            AppPageNames.Tenant.Settings,
                            L("Settings"),
                            url: "App/Settings",
                            icon: "flaticon-settings",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Tenant_Settings)
                        )
                    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.ContextOfOrganization,
                        L("ContextOfOrganization"),
                        icon: "fas fa-building"
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.ContextOfOrganization,
                        L("ContextOfOrganization"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-building"
                    )
                  ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.ExternalIssues,
                        L("ExternalIssues"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-building"
                    )
                  ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.InternalIssues,
                        L("InternalIssues"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-building"
                    )
                  ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Scope,
                        L("Scope"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-building"
                    )
                  ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.LifeCycleManagement,
                        L("LifeCycleManagement"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-building"
                    )
                  )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.RiskAndOpportunity,
                        L("RiskAndOpportunity"),
                        icon: "fas fa-bomb"
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.RiskAndOpportunity,
                        L("RiskAndOpportunity"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                  )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.HR,
                        L("HR"),
                        icon: "fas fa-child"
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Department,
                        L("Department"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Designation,
                        L("Designation"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Employee,
                        L("Employee"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.IdealCompetence,
                        L("IdealCompetence"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.CompetenceEvaluation,
                        L("CompetenceEvaluation"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Training,
                        L("Training"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    )
                  ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Marketing,
                        L("Marketing"),
                        icon: "fas fa-tv"
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Enquiry,
                        L("Enquiry"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.EnquiryFollowup,
                        L("EnquiryFollowup"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.EnquiryInternalPurposal,
                        L("EnquiryInternalPurposal"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.CustomerFeedback,
                        L("CustomerFeedback"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.DesignAndDevelopment,
                        L("DesignAndDevelopment"),
                        icon: "far fa-object-ungroup"
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.DesignAndDevelopment,
                        L("DesignAndDevelopment"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.DesignAndDevelopmentChanges,
                        L("DesignAndDevelopmentChanges"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Purchase,
                        L("Purchase"),
                        icon: "far fa-credit-card"
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.SupplierRegistration,
                        L("SupplierRegistration"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.PurchaseOrder,
                        L("PurchaseOrder"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.SupplierReevaluation,
                        L("SupplierReevaluation"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Operations,
                        L("Operations"),
                        icon: "fas fa-industry"
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.RawMaterial,
                        L("RawMaterial"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.ProductServiceProject,
                        L("ProductServiceProject"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.WorkOrder,
                        L("WorkOrder"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.ProcessIdentification,
                        L("ProcessIdentification"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.OperationPlanning,
                        L("OperationPlanning"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.ProcessValidation,
                        L("ProcessValidation"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.ExecutionPlan,
                        L("ExecutionPlan"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Equipment,
                        L("Equipment"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.CalibrationSchedule,
                        L("CalibrationSchedule"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.CalibrationLog,
                        L("CalibrationLog"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.PreventiveMaintenanceSchedule,
                        L("PreventiveMaintenanceSchedule"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.PreventiveMaintenanceLog,
                        L("PreventiveMaintenanceLog"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.BreakdownRecord,
                        L("BreakdownRecord"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.ExternalProperty,
                        L("ExternalProperty"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.KPI,
                        L("KPI"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.ChangeManagement,
                        L("ChangeManagement"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.PolicyAndObjective,
                        L("PolicyAndObjective"),
                        icon: "fas fa-flag"
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Policy,
                        L("Policy"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Objective,
                        L("Objective"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Quality,
                        L("Quality"),
                        icon: "fas fa-hand-peace"
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.IncomingInpectionQualityPlan,
                        L("IncomingInpectionQualityPlan"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.InProcessQualityPlan,
                        L("InProcessQualityPlan"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.FinalInpectionQualityPlan,
                        L("FinalInpectionQualityPlan"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.IncomingInpectionQualityRecord,
                        L("IncomingInpectionQualityRecord"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.InProcessQualityRecord,
                        L("InProcessQualityRecord"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.FinalInpectionQualityRecord,
                        L("FinalInpectionQualityRecord"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Improvement,
                        L("Improvement"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.DocumentedInformation,
                        L("DocumentedInformation"),
                        icon: "far fa-sticky-note"
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Documents,
                        L("Documents"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.ExternalDocuments,
                        L("ExternalDocuments"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.Manuals,
                        L("Manuals"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.NonConformance,
                        L("NonConformance"),
                        icon: "fas fa-bug"
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.NonConformance,
                        L("NonConformance"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.InternalAudit,
                        L("InternalAudit"),
                        icon: "fas fa-eye"
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Common.InternalAuditSchedules,
                        L("InternalAuditSchedules"),
                        url: "App/InternalAuditSchedules",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditSchedules)
                    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Common.InternalAuditPlans,
                        L("InternalAuditPlans"),
                        url: "App/InternalAuditPlans",
                        icon: "flaticon-more",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditPlans)
                    )
                )
                    //).AddItem(new MenuItemDefinition(
                    //    AppPageNames.Application.InternalAuditSchedule,
                    //    L("InternalAuditSchedule"),
                    //    url: "App/ContextOfOrganization",
                    //    icon: "fas fa-bomb"
                    //)
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.InternalAuditChecklistMaster,
                        L("InternalAuditChecklistMaster"),
                        url: "App/ContextOfOrganization",
                        icon: "fas fa-bomb"
                    )
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.MRM,
                        L("MRM"),
                        icon: "fas fa-exchange-alt"
                    ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.MRM,
                        L("MRM"),
                        url: "App/MRM",
                        icon: "fas fa-bomb"
                    )
                    )
                //).AddItem(new MenuItemDefinition(
                //        AppPageNames.Application.AuditManagement,
                //        L("Dashboard"),
                //        url: "App/AuditManagement",
                //        icon: "flaticon-line-graph"
                //    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Common.DemoUiComponents,
                        L("DemoUiComponents"),
                        url: "App/DemoUiComponents",
                        icon: "flaticon-shapes",
                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DemoUiComponents)
                    )
                ).AddItem(new MenuItemDefinition(
                        AppPageNames.Application.QMSMaster,
                        L("QMSMaster"),
                        icon: "flaticon-interface-8"
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.OrganizationUnits,
                            L("OrganizationUnits"),
                            url: "App/OrganizationUnits",
                            icon: "flaticon-map",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_OrganizationUnits)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.Roles,
                            L("Roles"),
                            url: "App/Roles",
                            icon: "flaticon-suitcase",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Roles)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.Users,
                            L("Users"),
                            url: "App/Users",
                            icon: "flaticon-users",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Users)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.Languages,
                            L("Languages"),
                            url: "App/Languages",
                            icon: "flaticon-tabs",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Languages)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.AuditLogs,
                            L("AuditLogs"),
                            url: "App/AuditLogs",
                            icon: "flaticon-folder-1",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_AuditLogs)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Host.Maintenance,
                            L("Maintenance"),
                            url: "App/Maintenance",
                            icon: "flaticon-lock",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Host_Maintenance)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Tenant.SubscriptionManagement,
                            L("Subscription"),
                            url: "App/SubscriptionManagement",
                            icon: "flaticon-refresh",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Tenant_SubscriptionManagement)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.UiCustomization,
                            L("VisualSettings"),
                            url: "App/UiCustomization",
                            icon: "flaticon-medical",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_UiCustomization)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.WebhookSubscriptions,
                            L("WebhookSubscriptions"),
                            url: "App/WebhookSubscription",
                            icon: "flaticon2-world",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_WebhookSubscription)
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Common.DynamicEntityParameters,
                            L("DynamicParameters"),
                            icon: "flaticon-interface-8"
                        ).AddItem(new MenuItemDefinition(
                                AppPageNames.Common.DynamicParameters,
                                L("Definitions"),
                                url: "App/DynamicParameter",
                                icon: "flaticon-map",
                                permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_DynamicParameters)
                            )
                        )
                        .AddItem(new MenuItemDefinition(
                                AppPageNames.Common.EntityDynamicParameters,
                                L("EntityDynamicParameters"),
                                url: "App/EntityDynamicParameter",
                                icon: "flaticon-map",
                                permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_EntityDynamicParameters)
                            )
                        )
                    ).AddItem(new MenuItemDefinition(
                            AppPageNames.Host.Settings,
                            L("Settings"),
                            url: "App/HostSettings",
                            icon: "flaticon-settings",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Host_Settings)
                        )
                    )
                    .AddItem(new MenuItemDefinition(
                            AppPageNames.Tenant.Settings,
                            L("Settings"),
                            url: "App/Settings",
                            icon: "flaticon-settings",
                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Tenant_Settings)
                        )
                    )
                );
        }

        private static ILocalizableString L(string name)
        {
            return new LocalizableString(name, GRCConsts.LocalizationSourceName);
        }
    }
}
//using Abp.Application.Navigation;
//using Abp.Authorization;
//using Abp.Localization;
//using GRC.Authorization;

//namespace GRC.Web.Areas.App.Startup
//{
//    public class AppNavigationProvider : NavigationProvider
//    {
//        public const string MenuName = "App";

//        public override void SetNavigation(INavigationProviderContext context)
//        {
//            var menu = context.Manager.Menus[MenuName] = new MenuDefinition(MenuName, new FixedLocalizableString("Main Menu"));

//            menu
//                .AddItem(new MenuItemDefinition(
//                        AppPageNames.Host.Dashboard,
//                        L("Dashboard"),
//                        url: "App/HostDashboard",
//                        icon: "flaticon-line-graph",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Host_Dashboard)
//                    )
//                )

//.AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.ManagementSystemTypes,
//                        L("ManagementSystemTypes"),
//                        url: "App/ManagementSystemTypes",
//                        icon: "flaticon-more",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementSystemTypes)
//                    )
//                )



//.AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.DocumentManagements,
//                        L("DocumentManagements"),
//                        url: "App/DocumentManagements",
//                        icon: "flaticon-more",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentManagements)
//                    )
//                )
//.AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.DisposalMethods,
//                        L("DisposalMethods"),
//                        url: "App/DisposalMethods",
//                        icon: "flaticon-more",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DisposalMethods)
//                    )
//                )
//.AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.MediaTypes,
//                        L("MediaTypes"),
//                        url: "App/MediaTypes",
//                        icon: "flaticon-more",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_MediaTypes)
//                    )
//                )
//.AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.DocumentCategories,
//                        L("DocumentCategories"),
//                        url: "App/DocumentCategories",
//                        icon: "flaticon-more",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentCategories)
//                    )
//                )
//.AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.DocumentTypes,
//                        L("DocumentTypes"),
//                        url: "App/DocumentTypes",
//                        icon: "flaticon-more",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentTypes)
//                    )
//                )

//.AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.MeetingAgendas,
//                        L("MeetingAgendas"),
//                        url: "App/MeetingAgendas",
//                        icon: "flaticon-more",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_MeetingAgendas)
//                    )
//                )
//.AddItem(new MenuItemDefinition(
//                    AppPageNames.Host.Tenants,
//                    L("Tenants"),
//                    url: "App/Tenants",
//                    icon: "flaticon-list-3",
//                    permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Tenants)
//                    )
//                ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Host.Editions,
//                        L("Editions"),
//                        url: "App/Editions",
//                        icon: "flaticon-app",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Editions)
//                    )
//                ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Tenant.Dashboard,
//                        L("Dashboard"),
//                        url: "App/TenantDashboard",
//                        icon: "flaticon-line-graph",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Tenant_Dashboard)
//                    )
//                ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.Administration,
//                        L("Administration"),
//                        icon: "flaticon-interface-8"
//                    ).AddItem(new MenuItemDefinition(
//                            AppPageNames.Common.OrganizationUnits,
//                            L("OrganizationUnits"),
//                            url: "App/OrganizationUnits",
//                            icon: "flaticon-map",
//                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_OrganizationUnits)
//                        )
//                    ).AddItem(new MenuItemDefinition(
//                            AppPageNames.Common.Roles,
//                            L("Roles"),
//                            url: "App/Roles",
//                            icon: "flaticon-suitcase",
//                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Roles)
//                        )
//                    ).AddItem(new MenuItemDefinition(
//                            AppPageNames.Common.Users,
//                            L("Users"),
//                            url: "App/Users",
//                            icon: "flaticon-users",
//                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Users)
//                        )
//                    )
//.AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.LTMeetingTypes,
//                        L("LTMeetingTypes"),
//                        url: "App/LTMeetingTypes",
//                        icon: "flaticon-more",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_LTMeetingTypes)
//                    )
//                )
//.AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.LTAuditCriterias,
//                        L("LTAuditCriterias"),
//                        url: "App/LTAuditCriterias",
//                        icon: "flaticon-more",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_LTAuditCriterias)
//                    )
//                )
//.AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.LTAuditTypes,
//                        L("LTAuditTypes"),
//                        url: "App/LTAuditTypes",
//                        icon: "flaticon-more",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_LTAuditTypes)
//                    )
//                )
//.AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.LTDesignations,
//                        L("LTDesignations"),
//                        url: "App/LTDesignations",
//                        icon: "flaticon-more",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_LTDesignations)
//                    )
//                )
//.AddItem(new MenuItemDefinition(
//                            AppPageNames.Common.Languages,
//                            L("Languages"),
//                            url: "App/Languages",
//                            icon: "flaticon-tabs",
//                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Languages)
//                        )
//                    ).AddItem(new MenuItemDefinition(
//                            AppPageNames.Common.AuditLogs,
//                            L("AuditLogs"),
//                            url: "App/AuditLogs",
//                            icon: "flaticon-folder-1",
//                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_AuditLogs)
//                        )
//                    ).AddItem(new MenuItemDefinition(
//                            AppPageNames.Host.Maintenance,
//                            L("Maintenance"),
//                            url: "App/Maintenance",
//                            icon: "flaticon-lock",
//                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Host_Maintenance)
//                        )
//                    ).AddItem(new MenuItemDefinition(
//                            AppPageNames.Tenant.SubscriptionManagement,
//                            L("Subscription"),
//                            url: "App/SubscriptionManagement",
//                            icon: "flaticon-refresh",
//                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Tenant_SubscriptionManagement)
//                        )
//                    ).AddItem(new MenuItemDefinition(
//                            AppPageNames.Common.UiCustomization,
//                            L("VisualSettings"),
//                            url: "App/UiCustomization",
//                            icon: "flaticon-medical",
//                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_UiCustomization)
//                        )
//                    ).AddItem(new MenuItemDefinition(
//                            AppPageNames.Common.WebhookSubscriptions,
//                            L("WebhookSubscriptions"),
//                            url: "App/WebhookSubscription",
//                            icon: "flaticon2-world",
//                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_WebhookSubscription)
//                        )
//                    ).AddItem(new MenuItemDefinition(
//                            AppPageNames.Common.DynamicEntityParameters,
//                            L("DynamicParameters"),
//                            icon: "flaticon-interface-8"
//                        ).AddItem(new MenuItemDefinition(
//                                AppPageNames.Common.DynamicParameters,
//                                L("Definitions"),
//                                url: "App/DynamicParameter",
//                                icon: "flaticon-map",
//                                permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_DynamicParameters)
//                            )
//                        )
//                        .AddItem(new MenuItemDefinition(
//                                AppPageNames.Common.EntityDynamicParameters,
//                                L("EntityDynamicParameters"),
//                                url: "App/EntityDynamicParameter",
//                                icon: "flaticon-map",
//                                permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_EntityDynamicParameters)
//                            )
//                        )
//                    ).AddItem(new MenuItemDefinition(
//                            AppPageNames.Host.Settings,
//                            L("Settings"),
//                            url: "App/HostSettings",
//                            icon: "flaticon-settings",
//                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Host_Settings)
//                        )
//                    )
//                    .AddItem(new MenuItemDefinition(
//                            AppPageNames.Tenant.Settings,
//                            L("Settings"),
//                            url: "App/Settings",
//                            icon: "flaticon-settings",
//                            permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Tenant_Settings)
//                        )
//                    )

//                ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.RiskAndOpportunity,
//                        L("RiskAndOpportunity"),
//                        icon: "fas fa-bomb"
//                    ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.RiskAndOpportunity,
//                        L("RiskAndOpportunity"),
//                        url: "App/ContextOfOrganization",
//                        icon: "fas fa-bomb"
//                    )
//                  )
//                ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.HR,
//                        L("HR"),
//                        icon: "fas fa-child"
//                    ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.Department,
//                        L("Department"),
//                        url: "App/ContextOfOrganization",
//                        icon: "fas fa-bomb"
//                    )
//                    ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.Designation,
//                        L("Designation"),
//                        url: "App/ContextOfOrganization",
//                        icon: "fas fa-bomb"
//                    )
//                    ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.Employee,
//                        L("Employee"),
//                        url: "App/ContextOfOrganization",
//                        icon: "fas fa-bomb"
//                    )
//                    ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.IdealCompetence,
//                        L("IdealCompetence"),
//                        url: "App/ContextOfOrganization",
//                        icon: "fas fa-bomb"
//                    )
//                    ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.CompetenceEvaluation,
//                        L("CompetenceEvaluation"),
//                        url: "App/ContextOfOrganization",
//                        icon: "fas fa-bomb"
//                    )
//                    ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.Training,
//                        L("Training"),
//                        url: "App/ContextOfOrganization",
//                        icon: "fas fa-bomb"
//                    )
//                    )

//                ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.DocumentedInformation,
//                        L("DocumentedInformation"),
//                        icon: "far fa-sticky-note"
//                    ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.Documents,
//                        L("Documents"),
//                        url: "App/ContextOfOrganization",
//                        icon: "fas fa-bomb"
//                    )
//                    ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.ExternalDocuments,
//                        L("ExternalDocuments"),
//                        url: "App/ContextOfOrganization",
//                        icon: "fas fa-bomb"
//                    )
//                    ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.Manuals,
//                        L("Manuals"),
//                        url: "App/ContextOfOrganization",
//                        icon: "fas fa-bomb"
//                    )
//                    )
//                ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.NonConformance,
//                        L("NonConformance"),
//                        icon: "fas fa-bug"
//                    ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.NonConformance,
//                        L("NonConformance"),
//                        url: "App/ContextOfOrganization",
//                        icon: "fas fa-bomb"
//                    )
//                    )
//                ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.InternalAudit,
//                        L("InternalAudit"),
//                        icon: "fas fa-eye"
//                    ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.InternalAuditSchedules,
//                        L("InternalAuditSchedules"),
//                        url: "App/InternalAuditSchedules",
//                        icon: "flaticon-more",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditSchedules)
//                    )
//                ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.InternalAuditPlans,
//                        L("InternalAuditPlans"),
//                        url: "App/InternalAuditPlans",
//                        icon: "flaticon-more",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditPlans)
//                    )
//                ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.ChecklistMasters,
//                        L("ChecklistMasters"),
//                        url: "App/ChecklistMasters",
//                        icon: "flaticon-more",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ChecklistMasters)
//                    )
//                )


//                    ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.MRM,
//                        L("MRM"),
//                        icon: "fas fa-exchange-alt"
//                    ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Application.MRM,
//                        L("MRM"),
//                        url: "App/MRM",
//                        icon: "fas fa-bomb"
//                    )
//                    )

//                ).AddItem(new MenuItemDefinition(
//                        AppPageNames.Common.DemoUiComponents,
//                        L("DemoUiComponents"),
//                        url: "App/DemoUiComponents",
//                        icon: "flaticon-shapes",
//                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DemoUiComponents)
//                    )
//                 );
//        }

//        private static ILocalizableString L(string name)
//        {
//            return new LocalizableString(name, GRCConsts.LocalizationSourceName);
//        }
//    }
//}

