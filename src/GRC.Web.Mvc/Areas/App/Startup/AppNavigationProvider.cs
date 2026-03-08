using Abp.Application.Features;
using Abp.Application.Navigation;
using Abp.Authorization;
using Abp.Localization;
using GRC.Authorization;
using GRC.Features;

namespace GRC.Web.Areas.App.Startup
{
    public class AppNavigationProvider : NavigationProvider
    {
        public const string MenuName = "App";

        public override void SetNavigation(INavigationProviderContext context)
        {
            var menu = context.Manager.Menus[MenuName] = new MenuDefinition(MenuName, new FixedLocalizableString("Main Menu"));

            menu
                .AddItem(new MenuItemDefinition(AppPageNames.Host.Dashboard, L("Dashboard"), url: "App/HostDashboard", icon: "fas fa-chart-line", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Host_Dashboard)))
                //.AddItem(new MenuItemDefinition(
                //        AppPageNames.Common.SalesReminders,
                //        L("SalesReminders"),
                //        url: "App/SalesReminders",
                //        icon: "flaticon-more",
                //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SalesReminders)
                //    )
                //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.Inspections,
                         //        L("Inspections"),
                         //        url: "App/Inspections",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Inspections)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.InspectionLocations,
                         //        L("InspectionLocations"),
                         //        url: "App/InspectionLocations",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InspectionLocations)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.InpectionTypes,
                         //        L("InpectionTypes"),
                         //        url: "App/InpectionTypes",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InpectionTypes)
                         //    )
                         //)
                         // .AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.KPIReportTemplates,
                         //        L("KPIReportTemplates"),
                         //        url: "App/KPIReportTemplates",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_KPIReportTemplates)
                         //    )
                         //)
                         //         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.BCExercises,
                         //        L("BCExercises"),
                         //        url: "App/BCExercises",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BCExercises)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.DifficultyTypes,
                         //        L("DifficultyTypes"),
                         //        url: "App/DifficultyTypes",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DifficultyTypes)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.ExerciseTypes,
                         //        L("ExerciseTypes"),
                         //        url: "App/ExerciseTypes",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ExerciseTypes)
                         //    )
                         //)

                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.BCRevoveryStrategies,
                         //        L("BCRevoveryStrategies"),
                         //        url: "App/BCRevoveryStrategies",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BCRevoveryStrategies)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.SalesVisitServices,
                         //        L("SalesVisitServices"),
                         //        url: "App/SalesVisitServices",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SalesVisitServices)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.SalesWeeklyPlanItems,
                         //        L("SalesWeeklyPlanItems"),
                         //        url: "App/SalesWeeklyPlanItems",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SalesWeeklyPlanItems)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.SalesVisits,
                         //        L("SalesVisits"),
                         //        url: "App/SalesVisits",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SalesVisits)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.SalesWeeklyPlans,
                         //        L("SalesWeeklyPlans"),
                         //        url: "App/SalesWeeklyPlans",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SalesWeeklyPlans)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.SalesTargets,
                         //        L("SalesTargets"),
                         //        url: "App/SalesTargets",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SalesTargets)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.SalesCompanies,
                         //        L("SalesCompanies"),
                         //        url: "App/SalesCompanies",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SalesCompanies)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.SalesTeamMembers,
                         //        L("SalesTeamMembers"),
                         //        url: "App/SalesTeamMembers",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SalesTeamMembers)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.SalesTeams,
                         //        L("SalesTeams"),
                         //        url: "App/SalesTeams",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SalesTeams)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.SalesServices,
                         //        L("SalesServices"),
                         //        url: "App/SalesServices",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SalesServices)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.SalesCompanyTypes,
                         //        L("SalesCompanyTypes"),
                         //        url: "App/SalesCompanyTypes",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SalesCompanyTypes)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.SalesAreas,
                         //        L("SalesAreas"),
                         //        url: "App/SalesAreas",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SalesAreas)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.KPIFormulaDependencies,
                         //        L("KPIFormulaDependencies"),
                         //        url: "App/KPIFormulaDependencies",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_KPIFormulaDependencies)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.MOCSubCategories,
                         //        L("MOCSubCategories"),
                         //        url: "App/MOCSubCategories",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_MOCSubCategories)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.MOCCategories,
                         //        L("MOCCategories"),
                         //        url: "App/MOCCategories",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_MOCCategories)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.ERMAssessments,
                         //        L("ERMAssessments"),
                         //        url: "App/ERMAssessments",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ERMAssessments)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.BIVendors,
                         //        L("BIVendors"),
                         //        url: "App/BIVendors",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BIVendors)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.BIGenerals,
                         //        L("BIGenerals"),
                         //        url: "App/BIGenerals",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BIGenerals)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.BIProcesses,
                         //        L("BIProcesses"),
                         //        url: "App/BIProcesses",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BIProcesses)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.BIDepartments,
                         //        L("BIDepartments"),
                         //        url: "App/BIDepartments",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BIDepartments)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.BusinessImpacts,
                         //        L("BusinessImpacts"),
                         //        url: "App/BusinessImpacts",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BusinessImpacts)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.BCMatrixes,
                         //        L("BCMatrixes"),
                         //        url: "App/BCMatrixes",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BCMatrixes)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.BCCriticalities,
                         //        L("BCCriticalities"),
                         //        url: "App/BCCriticalities",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BCCriticalities)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.BCRecoveryPointObjectives,
                         //        L("BCRecoveryPointObjectives"),
                         //        url: "App/BCRecoveryPointObjectives",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BCRecoveryPointObjectives)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.BCResources,
                         //        L("BCResources"),
                         //        url: "App/BCResources",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BCResources)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.BCSoftwares,
                         //        L("BCSoftwares"),
                         //        url: "App/BCSoftwares",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BCSoftwares)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.BCDependencies,
                         //        L("BCDependencies"),
                         //        url: "App/BCDependencies",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BCDependencies)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.BCMSTerms,
                         //        L("BCMSTerms"),
                         //        url: "App/BCMSTerms",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BCMSTerms)
                         //    )
                         //)
                         //         .AddItem(new MenuItemDefinition(
                         //                 AppPageNames.Common.Vendors,
                         //                 L("Vendors"),
                         //                 url: "App/Vendors",
                         //                 icon: "flaticon-more",
                         //                 permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Vendors)
                         //             )
                         //         )
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.EstimatesLossValues,
                         //        L("EstimatesLossValues"),
                         //        url: "App/EstimatesLossValues",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_EstimatesLossValues)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.EstimatedLossValues,
                         //        L("EstimatedLossValues"),
                         //        url: "App/EstimatedLossValues",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_EstimatedLossValues)
                         //    )
                         //)

                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.Dashboards,
                         //        L("Dashboards"),
                         //        url: "App/Dashboards",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Dashboards)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.InternalAuditActivityDepartments,
                         //        L("InternalAuditActivityDepartments"),
                         //        url: "App/InternalAuditActivityDepartments",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditActivityDepartments)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.TrainingRequireds,
                         //        L("TrainingRequireds"),
                         //        url: "App/TrainingRequireds",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TrainingRequireds)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.SkillSetResults,
                         //        L("SkillSetResults"),
                         //        url: "App/SkillSetResults",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SkillSetResults)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.TrainingRegisters,
                         //        L("TrainingRegisters"),
                         //        url: "App/TrainingRegisters",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TrainingRegisters)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.SkillsetCategories,
                         //        L("SkillsetCategories"),
                         //        url: "App/SkillsetCategories",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SkillsetCategories)
                         //    )
                         //)

                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.KPIRisks,
                         //        L("KPIRisks"),
                         //        url: "App/KPIRisks",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_KPIRisks)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.ProjectRisks,
                         //        L("ProjectRisks"),
                         //        url: "App/ProjectRisks",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ProjectRisks)
                         //    )
                         //)
                         //         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.RiskAppetites,
                         //        L("RiskAppetites"),
                         //        url: "App/RiskAppetites",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_RiskAppetites)
                         //    )
                         //)

                         .AddItem(new MenuItemDefinition(AppPageNames.Host.Tenants, L("Tenants"), url: "App/Tenants", icon: "fas fa-user-cog", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Tenants)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Host.Editions, L("Editions"), url: "App/Editions", icon: "fas fa-window-frame", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Editions)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Tenant.Dashboard, L("Dashboard"), url: "App/TenantDashboard", icon: "fas fa-chart-line", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Tenant_Dashboard)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Common.MyApprovals, L("MyApprovals"), url: "App/ProjectFiles", icon: "fas fa-file-signature", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentManagements), featureDependency: new SimpleFeatureDependency(AppFeatures.DocumentsManagement)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Common.Administration, L("Administration"), icon: "fas fa-abacus")
                         //   .AddItem(new MenuItemDefinition(AppPageNames.Common.Locations, L("Locations"), url: "App/Locations", icon: "fas fa-location-circle", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Locations)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Common.LTDesignations, L("LTDesignations"), url: "App/LTDesignations", icon: "fas fa-user-tie", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_LTDesignations)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Common.OrganizationUnits, L("OrganizationUnits"), url: "App/OrganizationUnits", icon: "fas fa-folder-tree", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_OrganizationUnits)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Common.Roles, L("Roles"), url: "App/Roles", icon: "fas fa-suitcase", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Roles)))
                          .AddItem(new MenuItemDefinition(AppPageNames.Common.Users, L("Users"), url: "App/Users", icon: "fas fa-users", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Users)))
                          //.AddItem(new MenuItemDefinition(
                          //        AppPageNames.Host.AutidTypeTranslates,
                          //        L("AutidTypeTranslates"),
                          //        url: "App/AutidTypeTranslates",
                          //        icon: "flaticon-more",
                          //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_AutidTypeTranslates)
                          //    )
                          //)
                          .AddItem(new MenuItemDefinition(AppPageNames.Common.TblTeams, L("Teams"), url: "App/TblTeams", icon: "fas fa-users-crown", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblTeams)))

                          //.AddItem(new MenuItemDefinition(
                          //        AppPageNames.Common.Reports,
                          //        L("Reports"),
                          //        url: "App/Reports",
                          //        icon: "flaticon-more",
                          //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Reports)
                          //    )
                          //)
                          .AddItem(new MenuItemDefinition(AppPageNames.Host.Sectors, L("Sectors"), url: "App/Sectors", icon: "fas fa-sliders-h", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Sectors)))

                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.RecordPermissions,
                         //        L("RecordPermissions"),
                         //        url: "App/RecordPermissions",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_RecordPermissions)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.RiskTypeExamples,
                         //        L("RiskTypeExamples"),
                         //        url: "App/RiskTypeExamples",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_RiskTypeExamples)
                         //    )
                         //)

                         .AddItem(new MenuItemDefinition(AppPageNames.Common.Languages, L("Languages"), url: "App/Languages", icon: "fas fa-language", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Languages)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Common.AuditLogs, L("AuditLogs"), url: "App/AuditLogs", icon: "fas fa-folder-open", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_AuditLogs)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Host.Maintenance, L("Maintenance"), url: "App/Maintenance", icon: "fas fa-lock-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Host_Maintenance)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Tenant.SubscriptionManagement, L("Subscription"), url: "App/SubscriptionManagement", icon: "fas fa-repeat", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Tenant_SubscriptionManagement)))
                          .AddItem(new MenuItemDefinition(AppPageNames.Tenant.Settings, L("Settings"), url: "App/Settings", icon: "fas fa-cog", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Tenant_Settings)))
                          // .AddItem(new MenuItemDefinition(AppPageNames.Common.Elsa,L("Workflows"), url: "/Workflows",icon: "flaticon-map",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Workflows))))

                          //.AddItem(new MenuItemDefinition(AppPageNames.Common.UiCustomization,L("VisualSettings"), url: "App/UiCustomization",icon: "flaticon-medical",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_UiCustomization)))
                          // .AddItem(new MenuItemDefinition(AppPageNames.Common.WebhookSubscriptions, L("WebhookSubscriptions"), url: "App/WebhookSubscription", icon: "fas fa-globe", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_WebhookSubscription))))

                          // .AddItem(new MenuItemDefinition(AppPageNames.Common.DynamicEntityParameters,L("DynamicParameters"), icon: "flaticon-interface-8"))
                          // .AddItem(new MenuItemDefinition(AppPageNames.Common.DynamicParameters, L("Definitions"),url: "App/DynamicParameter",icon: "flaticon-map",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_DynamicParameters)))
                          //  .AddItem(new MenuItemDefinition(AppPageNames.Common.EntityDynamicParameters, L("EntityDynamicParameters"),url: "App/EntityDynamicParameter",icon: "flaticon-map",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_EntityDynamicParameters))))

                          .AddItem(new MenuItemDefinition(AppPageNames.Host.Settings, L("Settings"), url: "App/HostSettings", icon: "fas fa-cog", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Host_Settings))))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.OrganizationalCharts, L("OrganizationalCharts"), url: "App/OrganizationalCharts", icon: "fas fa-sitemap", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_OrganizationalCharts), featureDependency: new SimpleFeatureDependency(AppFeatures.OrganizationalContext)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.AnalyticsTwelves, L("AnalyticsTwelves"), url: "App/AnalyticsTwelves", icon: "fas fa-analytics", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AnalyticsTwelves), featureDependency: new SimpleFeatureDependency(AppFeatures.DataVisualization)))

                           .AddItem(new MenuItemDefinition(AppPageNames.Common.BusinessImpacts, L("BusinessImpacts"), icon: "fas fa-business-time", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BusinessImpacts), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM))
                          .AddItem(new MenuItemDefinition(AppPageNames.Common.BusinessImpacts, L("Home"), url: "App/BusinessImpacts", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BusinessImpacts)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.BusinessImpactDashboard, L("Dashboard"), url: "App/BusinessImpacts/Dashboard", icon: "fas fa-tachometer-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BusinessImpacts)))
                           .AddItem(new MenuItemDefinition(AppPageNames.Common.BCDependencies, L("Dependency"), url: "App/BusinessImpacts/Dependency", icon: "fas fa-exchange-alt"))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.BCPlans, L("BCP"), url: "App/BCPlans", icon: "fas fa-money-check-edit"))
                          .AddItem(new MenuItemDefinition(AppPageNames.Common.BCExercises, L("Exercises"), url: "App/BCExercises", icon: "fas fa-book-reader"))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.BusinessImpactSetup, L("Setup"), url: "App/BusinessImpacts/Setup", icon: "fa fa-wrench")))

                                       //    SALES VISIT MANAGER
                                       .AddItem(new MenuItemDefinition(AppPageNames.Common.SalesVisitManager, L("SalesVisitManager"), url: "App/SalesVisits/SalesLandingPage", icon: "fas fa-handshake", featureDependency: new SimpleFeatureDependency(AppFeatures.SalesVisitManager))
                                           //.AddItem(new MenuItemDefinition(AppPageNames.Common.SalesLandingPage, L("Home"), url: "App/SalesVisits/SalesLandingPage", icon: "fas fa-home"))
                                           //.AddItem(new MenuItemDefinition(AppPageNames.Common.SalesVisits, L("VisitLog"), url: "App/SalesVisits", icon: "fas fa-list-alt"))
                                           //.AddItem(new MenuItemDefinition(AppPageNames.Common.SalesVisitManagerDashboard, L("Dashboard"), url: "App/SalesVisits/SalesDashboard", icon: "fas fa-tachometer-alt"))
                                           //.AddItem(new MenuItemDefinition(AppPageNames.Common.SalesVisitManagerManagerDashboard, L("ManagerDashboard"), url: "App/SalesVisits/ManagerDashboard", icon: "fas fa-users-cog"))
                                           //.AddItem(new MenuItemDefinition(AppPageNames.Common.SalesWeeklyPlans, L("PlanningHub"), url: "App/SalesWeeklyPlans", icon: "fas fa-calendar-week"))
                                           //.AddItem(new MenuItemDefinition(AppPageNames.Common.SalesExecutionHub, L("ExecutionHub"), url: "App/SalesWeeklyPlans/ExecutionHub", icon: "fas fa-clipboard-check"))
                                           //.AddItem(new MenuItemDefinition(AppPageNames.Common.SalesTeams, L("TeamHub"), url: "App/SalesTeams", icon: "fas fa-users"))
                                           //.AddItem(new MenuItemDefinition(AppPageNames.Common.SalesCompanies, L("CompanyHub"), url: "App/SalesCompanies", icon: "fas fa-building"))
                                           //.AddItem(new MenuItemDefinition(AppPageNames.Common.SalesVisitManagerSetup, L("Setup"), url: "App/SalesVisits/Setup", icon: "fa fa-wrench"))
                                       )
                                       //    .AddItem(new MenuItemDefinition(AppPageNames.Common.AnalyticsTwelves, L("Dashboard"), url: "App/AnalyticsTwelves", icon: "fas fa-analytics", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AnalyticsTwelves))))
                                       //      .AddItem(new MenuItemDefinition(AppPageNames.Common.AnayticsSetup, L("Setup"), url: "App/AnalyticsTwelves/Setup", icon: "fa fa-wrench")))

                                       ////           QMS                      //////////////////////////////

                                       //        .AddItem(new MenuItemDefinition(AppPageNames.Application.ManagementSystem, L("ManagementSystem"), icon: "fas fa-cogs")
                                       ////           .AddItem(new MenuItemDefinition(AppPageNames.Application.ContextOfOrganization, L("ContextOfOrganization"), icon: "fas fa-building", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ContextOfOrganizations))
                                       ////          .AddItem(new MenuItemDefinition(AppPageNames.Common.ContextOfOrganizations, L("ContextOfOrganization"), url: "App/ContextOfOrganizations", icon: "fas fa-building", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ContextOfOrganizations)))
                                       //   .AddItem(new MenuItemDefinition(AppPageNames.Common.IssueCategories, L("IssueCategories"), url: "App/IssueCategories", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IssueCategories)))
                                       //      .AddItem(new MenuItemDefinition(AppPageNames.Common.IssueTypes, L("IssueTypes"), url: "App/IssueTypes", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IssueTypes)))

                                       //                   .AddItem(new MenuItemDefinition(AppPageNames.Common.InterestedParties, L("InterestedParties"), url: "App/InterestedParties", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InterestedParties)))
                                       //    .AddItem(new MenuItemDefinition(AppPageNames.Application.ExternalIssues, L("ExternalIssues"), url: "App/ExternalIssues", icon: "fas fa-wrench"))
                                       //   .AddItem(new MenuItemDefinition(AppPageNames.Application.InternalIssues, L("InternalIssues"), url: "App/InternalIssues", icon: "fas fa-wrench"))
                                       //                 .AddItem(new MenuItemDefinition(AppPageNames.Application.InternalIssues, L("InternalAndExternalIssues"), url: "App/ContextIssues", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalIssues)))
                                       //.AddItem(new MenuItemDefinition(AppPageNames.Common.ExternalIssues, L("ExternalIssues"), url: "App/ContextIssues", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ExternalIssues)))
                                       //              .AddItem(new MenuItemDefinition(AppPageNames.Common.InterestedPartyIssues, L("InterestedPartyIssues"), url: "App/InterestedPartyIssues", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InterestedPartyIssues))))
                                       //        .AddItem(new MenuItemDefinition(AppPageNames.Application.Scope, L("Scope"), url: "App/ContextOfOrganization", icon: "fas fa-building")))

                                       .AddItem(new MenuItemDefinition(AppPageNames.Common.ContextOfOrganizations, L("ContextOfOrganization"), icon: "fas fa-building", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ContextOfOrganizations), featureDependency: new SimpleFeatureDependency(AppFeatures.OrganizationalContext))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.ContextOfOrganizations, L("Home"), url: "App/ContextOfOrganizations", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ContextOfOrganizations))))

                                      //.AddItem(new MenuItemDefinition(AppPageNames.Common.ContextOfOrganizationsSetup, L("Setup"), url: "App/ContextOfOrganizations/Setup", icon: "fa fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ContextOfOrganizations))))

                                      .AddItem(new MenuItemDefinition(AppPageNames.Common.Todolists, L("TaskManagement"), icon: "fas fa-tasks", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Todolists), featureDependency: new SimpleFeatureDependency(AppFeatures.TaskManagement))
                                       .AddItem(new MenuItemDefinition(AppPageNames.Common.Todolists, L("Home"), url: "App/Todolists", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Todolists)))
                                      .AddItem(new MenuItemDefinition(AppPageNames.Common.TaskDashboard, L("Dashboard"), url: "App/Todolists/Dashboard", icon: "fas fa-tachometer-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Todolists)))
                                       .AddItem(new MenuItemDefinition(AppPageNames.Common.TodoTaskReport, L("Report"), url: "App/Todolists/TodoTaskInnerFilterReport", icon: "fas fa-file-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Todolists))))

                                      .AddItem(new MenuItemDefinition(AppPageNames.Common.ManagementOfChanges, L("ManagementOfChanges"), icon: "fas fa-repeat", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementOfChanges), featureDependency: new SimpleFeatureDependency(AppFeatures.MOC))
                                    .AddItem(new MenuItemDefinition(AppPageNames.Common.ManagementOfChanges, L("Home"), url: "App/ManagementOfChanges", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementOfChanges)))
                                 .AddItem(new MenuItemDefinition(AppPageNames.Common.ManagementOfChangesSetup, L("Setup"), url: "App/ManagementOfChanges/Setup", icon: "fa fa-wrench")))

                //.AddItem(new MenuItemDefinition(AppPageNames.Common.ManagementOfChanges, L("ManagementOfChanges"), url: "App/ManagementOfChanges", icon: "fas fa-repeat", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementOfChanges)))
                //  .AddItem(new MenuItemDefinition(AppPageNames.Application.Employee, L("EmployeeManagement"), icon: "fas fa-users-cog"))
                //  .AddItem(new MenuItemDefinition(AppPageNames.Application.Training, L("TrainingManagement"), icon: "fas fa-chalkboard-teacher"))

                // .AddItem(new MenuItemDefinition(AppPageNames.Common.CorrectiveActions,L("CorrectiveActionsManagement"),url: "App/CorrectiveActions", icon: "fas fa-bug", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_CorrectiveActions)))
                //.AddItem(new MenuItemDefinition(AppPageNames.Common.SkillSets, L("SkillSets"), url: "App/SkillSets", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SkillSets)))
                .AddItem(new MenuItemDefinition(AppPageNames.Common.Trainings, L("Trainings"), icon: "fas fa-users-class", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Trainings), featureDependency: new SimpleFeatureDependency(AppFeatures.Training))
                               .AddItem(new MenuItemDefinition(AppPageNames.Common.Trainings, L("Home"), url: "App/Trainings", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Trainings)))

                .AddItem(new MenuItemDefinition(AppPageNames.Common.TrainingDashboard, L("Dashboard"), url: "App/Trainings/Dashboard", icon: "fas fa-tachometer-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Trainings)))
                .AddItem(new MenuItemDefinition(AppPageNames.Common.SkillSets, L("SkillSetsHub"), url: "App/SkillSets", icon: "fas fa-th", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SkillSets)))
                .AddItem(new MenuItemDefinition(AppPageNames.Common.TrainingsSetup, L("TrainingHub"), url: "App/Trainings/Setup", icon: "fa fa-wrench")))

                 .AddItem(new MenuItemDefinition(AppPageNames.Common.CorrectiveActions, L("CorrectiveActionsManagement"), icon: "fas fa-project-diagram", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_CorrectiveActions), featureDependency: new SimpleFeatureDependency(AppFeatures.CorrectiveActions))
                  .AddItem(new MenuItemDefinition(AppPageNames.Common.CorrectiveActions, L("Home"), url: "App/CorrectiveActions", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_CorrectiveActions)))
                  .AddItem(new MenuItemDefinition(AppPageNames.Common.CorrectiveActionsDashboard, L("Dashboard"), url: "App/CorrectiveActions/Dashboard", icon: "fa fa-wrench")))

                                      .AddItem(new MenuItemDefinition(AppPageNames.Application.RiskManagement, L("RiskManagement"), icon: "fas fa-bomb", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Risks), featureDependency: new SimpleFeatureDependency(AppFeatures.Risk))
                                                     //    .AddItem(new MenuItemDefinition(AppPageNames.Common.Consequences,L("Consequences"),url: "App/Consequences",icon: "flaticon-more"))
                                                     //   .AddItem(new MenuItemDefinition(AppPageNames.Common.Likelihoods,L("Likelihoods"), url: "App/Likelihoods",icon: "flaticon-more"))
                                                     //  .AddItem(new MenuItemDefinition(AppPageNames.Common.LegendKeys,L("LegendKeys"),url: "App/LegendKeys",icon: "flaticon-more"))
                                                     //       .AddItem(new MenuItemDefinition(AppPageNames.Common.RiskMatrix, L("RiskMatrix"), url: "App/Risks/RiskMatrix", icon: "fas fa-wrench"))

                                                     //  .AddItem(new MenuItemDefinition(AppPageNames.Common.RiskTypes,L("RiskTypes"),url: "App/RiskTypes",icon: "fas fa-wrench"))
                                                     //  .AddItem(new MenuItemDefinition(AppPageNames.Common.RiskImpacts,L("RiskImpacts"),url: "App/RiskImpacts",icon: "fas fa-wrench"))
                                                     .AddItem(new MenuItemDefinition(AppPageNames.Common.Risks, L("Home"), url: "App/Risks", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Risks)))

                                      .AddItem(new MenuItemDefinition(AppPageNames.Common.RiskDashboard, L("Dashboard"), url: "App/Risks/Dashboard", icon: "fas fa-tachometer-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Risks)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.RiskAppetites, L("StrategyHub"), url: "App/RiskAppetites", icon: "fas fa-table", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Risks)))
                          //    .AddItem(new MenuItemDefinition(AppPageNames.Common.RiskAppetites, L("StrategyHub"), url: "App/RiskAppetites", icon: "fas fa-table", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Risks)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.ResourceCenter, L("ResourceCenter"), url: "App/Risks/ResourceCenter", icon: "fas fa-books", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Risks)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.ERMCapabilityAssessment, L("ERMCapabilityAssessment"), url: "App/Risks/ERMCapabilityAssessment", icon: "fas fa-chart-line", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ERMCapabilityAssessment)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.RisksSetup, L("Setup"), url: "App/Risks/Setup", icon: "fa fa-wrench")))

                          //                    .AddItem(new MenuItemDefinition(AppPageNames.Common.KPIs, L("KPIManagement"), url: "App/KPIs", icon: "fas fa-clipboard-list-check", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_KPIs), featureDependency: new SimpleFeatureDependency(AppFeatures.KPIs))
                          //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.KPIs, L("Home"), url: "App/KPIs", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_KPIs)))

                          // .AddItem(new MenuItemDefinition(AppPageNames.Common.KPIDashboard, L("Dashboard"), url: "App/KPIs/Dashboard", icon: "fas fa-tachometer-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_KPIs)))

                          //.AddItem(new MenuItemDefinition(AppPageNames.Common.BCMSetup, L("Setup"), url: "App/KPIs/Setup", icon: "fa fa-wrench")))

                          //            .AddItem(new MenuItemDefinition(AppPageNames.Application.HR, L("HR"), icon: "fas fa-child")
                          //          .AddItem(new MenuItemDefinition(AppPageNames.Application.Designation, L("Designation"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //        .AddItem(new MenuItemDefinition(AppPageNames.Application.Employee, L("Employee"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //      .AddItem(new MenuItemDefinition(AppPageNames.Application.IdealCompetence, L("IdealCompetence"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //    .AddItem(new MenuItemDefinition(AppPageNames.Application.CompetenceEvaluation, L("CompetenceEvaluation"), url: "App/ContextOfOrganization", icon: "fas fa-bomb")))

                          //  .AddItem(new MenuItemDefinition(AppPageNames.Application.Marketing, L("Marketing"), icon: "fas fa-tv")
                          //.AddItem(new MenuItemDefinition(AppPageNames.Application.Enquiry, L("Enquiry"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //                      .AddItem(new MenuItemDefinition(AppPageNames.Application.EnquiryFollowup, L("EnquiryFollowup"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //                    .AddItem(new MenuItemDefinition(AppPageNames.Application.EnquiryInternalPurposal, L("EnquiryInternalPurposal"), url: "App/ContextOfOrganization", icon: "fas fa-bomb")))

                          //                  .AddItem(new MenuItemDefinition(AppPageNames.Application.DesignAndDevelopment, L("DesignAndDevelopment"), icon: "far fa-object-ungroup")
                          //                .AddItem(new MenuItemDefinition(AppPageNames.Application.DesignAndDevelopment, L("DesignAndDevelopment"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //              .AddItem(new MenuItemDefinition(AppPageNames.Application.DesignAndDevelopmentChanges, L("DesignAndDevelopmentChanges"), url: "App/ContextOfOrganization", icon: "fas fa-bomb")))

                          //            .AddItem(new MenuItemDefinition(AppPageNames.Application.Purchase, L("Purchase"), icon: "far fa-credit-card")
                          //          .AddItem(new MenuItemDefinition(AppPageNames.Application.SupplierRegistration, L("SupplierRegistration"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //                   .AddItem(new MenuItemDefinition(AppPageNames.Application.PurchaseOrder, L("PurchaseOrder"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //                  .AddItem(new MenuItemDefinition(AppPageNames.Application.SupplierReevaluation, L("SupplierReevaluation"), url: "App/ContextOfOrganization", icon: "fas fa-bomb")))

                          //                .AddItem(new MenuItemDefinition(AppPageNames.Application.Operations, L("Operations"), icon: "fas fa-industry")
                          //                 .AddItem(new MenuItemDefinition(AppPageNames.Application.IncomingMaterial, L("RawMaterial"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //               .AddItem(new MenuItemDefinition(AppPageNames.Application.WorkOrder, L("WorkOrder"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //             .AddItem(new MenuItemDefinition(AppPageNames.Application.ProcessIdentification, L("ProcessIdentification"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //                   .AddItem(new MenuItemDefinition(AppPageNames.Application.OperationPlanning, L("OperationPlanning"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //                 .AddItem(new MenuItemDefinition(AppPageNames.Application.ProcessValidation, L("ProcessValidation"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //               .AddItem(new MenuItemDefinition(AppPageNames.Application.ExecutionPlan, L("ExecutionPlan"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //             .AddItem(new MenuItemDefinition(AppPageNames.Application.Equipment, L("Equipment"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //           .AddItem(new MenuItemDefinition(AppPageNames.Application.CalibrationLog, L("CalibrationLog"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //         .AddItem(new MenuItemDefinition(AppPageNames.Application.PreventiveMaintenanceSchedule, L("PreventiveMaintenanceSchedule"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //               .AddItem(new MenuItemDefinition(AppPageNames.Application.BreakdownRecord, L("BreakdownRecord"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //             .AddItem(new MenuItemDefinition(AppPageNames.Application.ExternalProperty, L("ExternalProperty"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //           .AddItem(new MenuItemDefinition(AppPageNames.Application.KPI, L("KPI"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //         .AddItem(new MenuItemDefinition(AppPageNames.Application.ChangeManagement, L("ChangeManagement"), url: "App/ContextOfOrganization", icon: "fas fa-bomb")))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.Objectives, L("StrategyManagement"), icon: "fas fa-chess-knight", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Objectives), featureDependency: new SimpleFeatureDependency(AppFeatures.OKR))
                                                                              //    .AddItem(new MenuItemDefinition(AppPageNames.Application.KeyResult, L("KeyResults"), url: "App/Objectives/KeyResults", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ObjectiveLevels)))
                                                                              //   .AddItem(new MenuItemDefinition(AppPageNames.Common.ObjectiveLevels, L("ObjectiveLevels"), url: "App/ObjectiveLevels", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ObjectiveLevels)))
                                                                              //                       .AddItem(new MenuItemDefinition(AppPageNames.Common.ObjectiveHints, L("ObjectiveHints"), url: "App/ObjectiveHints", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ObjectiveHints)))
                                                                              .AddItem(new MenuItemDefinition(AppPageNames.Common.Objectives, L("Home"), url: "App/Objectives", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Objectives)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.ObjectiveDashboard, L("Dashboard"), url: "App/Objectives/Dashboard", icon: "fas fa-tachometer-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Objectives)))

                                                    .AddItem(new MenuItemDefinition(AppPageNames.Common.StrategyHub, L("StrategyHub"), url: "App/Objectives/StrategyHub", icon: "fas fa-object-group", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Objectives)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.ObjectiveSetup, L("Setup"), url: "App/Objectives/Setup", icon: "fa fa-wrench")))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.KPIs, L("KPIManagement"), url: "App/KPIs", icon: "fas fa-clipboard-list-check", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_KPIs), featureDependency: new SimpleFeatureDependency(AppFeatures.KPIs))
                                                   .AddItem(new MenuItemDefinition(AppPageNames.Common.KPIs, L("Home"), url: "App/KPIs", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_KPIs)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.KPIDashboard, L("Dashboard"), url: "App/KPIs/Dashboard", icon: "fas fa-tachometer-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_KPIs)))

                         .AddItem(new MenuItemDefinition(AppPageNames.Common.KPISetup, L("Setup"), url: "App/KPIs/Setup", icon: "fa fa-wrench")))

                         .AddItem(new MenuItemDefinition(AppPageNames.Common.Projects, L("WorkManagement"), icon: "fas fa-chart-network", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Projects), featureDependency: new SimpleFeatureDependency(AppFeatures.WorkManagement))
                                                                             .AddItem(new MenuItemDefinition(AppPageNames.Common.Projects, L("Home"), url: "App/Projects", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Projects)))

                           .AddItem(new MenuItemDefinition(AppPageNames.Common.WorkManagementDashboard, L("Dashboard"), url: "App/Projects/Dashboard", icon: "fas fa-tachometer-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Projects)))

                           .AddItem(new MenuItemDefinition(AppPageNames.Common.ProjectSetup, L("Setup"), url: "App/Projects/Setup", icon: "fa fa-wrench")))

                          // .AddItem(new MenuItemDefinition(AppPageNames.Common.ImprovementProjects, L("ImprovementProjects"), icon: "fas fa-lightbulb-on", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ImprovementProjects))
                          //// .AddItem(new MenuItemDefinition(AppPageNames.Common.ProjectTypes, L("ProjectTypes"), url: "App/ProjectTypes", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ProjectTypes)))
                          ////   .AddItem(new MenuItemDefinition(AppPageNames.Common.ProjectSubTypes, L("ProjectSubTypes"), url: "App/ProjectSubTypes", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ProjectSubTypes)))
                          ////    .AddItem(new MenuItemDefinition(AppPageNames.Common.Goals, L("Goals"), url: "App/Goals", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Goals)))
                          ////   .AddItem(new MenuItemDefinition(AppPageNames.Common.RequiredResouses, L("RequiredResouses"), url: "App/RequiredResouses", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_RequiredResouses)))
                          //.AddItem(new MenuItemDefinition(AppPageNames.Common.ImprovementProjects, L("Dashboard"), url: "App/ImprovementProjects", icon: "fas fa-lightbulb-on", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ImprovementProjects)))
                          //.AddItem(new MenuItemDefinition(AppPageNames.Common.ImprovementProjectsSetup, L("Setup"), url: "App/ImprovementProjects/Setup", icon: "fa fa-wrench")))

                          //                          .AddItem(new MenuItemDefinition(AppPageNames.Application.Quality, L("Quality"), icon: "fas fa-hand-peace")
                          //                        .AddItem(new MenuItemDefinition(AppPageNames.Application.IncomingInpectionQualityPlan, L("IncomingInpectionQualityPlan"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //                      .AddItem(new MenuItemDefinition(AppPageNames.Application.InProcessQualityPlan, L("InProcessQualityPlan"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //                    .AddItem(new MenuItemDefinition(AppPageNames.Application.FinalInpectionQualityPlan, L("FinalInpectionQualityPlan"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //                 .AddItem(new MenuItemDefinition(AppPageNames.Application.IncomingInpectionQualityRecord, L("IncomingInpectionQualityRecord"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //               .AddItem(new MenuItemDefinition(AppPageNames.Application.InProcessQualityRecord, L("InProcessQualityRecord"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //              .AddItem(new MenuItemDefinition(AppPageNames.Application.FinalInpectionQualityRecord, L("FinalInpectionQualityRecord"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
                          //            .AddItem(new MenuItemDefinition(AppPageNames.Application.Improvement, L("Improvement"), url: "App/ContextOfOrganization", icon: "fas fa-bomb")))

                          .AddItem(new MenuItemDefinition(AppPageNames.Application.DocumentedInformation, L("DocumentedInformation"), icon: "fas fa-books", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentManagements), featureDependency: new SimpleFeatureDependency(AppFeatures.DocumentsManagement))
                                                     //     .AddItem(new MenuItemDefinition(AppPageNames.Common.DocumentCategories, L("DocumentCategories"), url: "App/DocumentCategories", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentCategories)))
                                                     //    .AddItem(new MenuItemDefinition(AppPageNames.Common.MediaTypes, L("MediaTypes"), url: "App/MediaTypes", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_MediaTypes)))
                                                     //    .AddItem(new MenuItemDefinition(AppPageNames.Common.DocumentTypes, L("DocumentTypes"), url: "App/DocumentTypes", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentTypes)))
                                                     .AddItem(new MenuItemDefinition(AppPageNames.Application.Documents, L("Home"), url: "App/DocumentManagements", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentManagements)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Application.DocumentDashboard, L("Dashboard"), url: "App/DocumentManagements/Dashboard", icon: "fas fa-tachometer-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentManagements)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.DocumentManagementsSetup, L("Setup"), url: "App/DocumentManagements/Setup", icon: "fa fa-wrench")))

                           .AddItem(new MenuItemDefinition(AppPageNames.Common.FormBuilders, L("FormBuilder"), icon: "fas fa-cabinet-filing", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_FormBuilders), featureDependency: new SimpleFeatureDependency(AppFeatures.FormBuilder))
                          //     .AddItem(new MenuItemDefinition(AppPageNames.Common.DocumentCategories, L("DocumentCategories"), url: "App/DocumentCategories", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentCategories)))
                          //    .AddItem(new MenuItemDefinition(AppPageNames.Common.MediaTypes, L("MediaTypes"), url: "App/MediaTypes", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_MediaTypes)))
                          //    .AddItem(new MenuItemDefinition(AppPageNames.Common.DocumentTypes, L("DocumentTypes"), url: "App/DocumentTypes", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentTypes)))
                          .AddItem(new MenuItemDefinition(AppPageNames.Common.FormBuilders, L("Home"), url: "App/FormBuilders", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_FormBuilders)))
                          .AddItem(new MenuItemDefinition(AppPageNames.Common.FormBuildersSetup, L("Setup"), url: "App/FormBuilders/Setup", icon: "fa fa-wrench")))

                                     //   .AddItem(new MenuItemDefinition(AppPageNames.Application.ExternalDocuments, L("ExternalDocuments"), url: "App/DocumentManagements", icon: "fas fa-bomb", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DisposalMethods)))
                                     //   .AddItem(new MenuItemDefinition(AppPageNames.Application.Manuals, L("Manuals"), url: "App/DocumentManagements", icon: "fas fa-bomb", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DisposalMethods))))

                                     //  .AddItem(new MenuItemDefinition(AppPageNames.Common.IncidentEstimators, L("IncidentCostEstimator"), icon: "fas fa-calculator")
                                     //  .AddItem(new MenuItemDefinition(AppPageNames.Common.IncidentEstimators, L("Dashboard"), url: "App/IncidentEstimators", icon: "fas fa-calculator-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentEstimators)))
                                     //.AddItem(new MenuItemDefinition(AppPageNames.Common.IncidentCosts, L("Setup"),url: "App/IncidentEstimators/Setup", icon: "fa fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentCosts))))
                                     .AddItem(new MenuItemDefinition(AppPageNames.Common.Inspections, L("Inspection"), icon: "fas fa-exclamation-circle", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Inspections), featureDependency: new SimpleFeatureDependency(AppFeatures.InspectionsManagement))
                                   .AddItem(new MenuItemDefinition(AppPageNames.Common.Inspections, L("Home"), url: "App/Inspections", icon: "fas fa-exclamation", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Inspections), featureDependency: new SimpleFeatureDependency(AppFeatures.InspectionsManagement)))
                                   .AddItem(new MenuItemDefinition(AppPageNames.Common.InspectionsDashboard, L("Dashboard"), url: "App/Inspections/Dashboard", icon: "fas fa-tachometer-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Inspections)))
                                   .AddItem(new MenuItemDefinition(AppPageNames.Common.InspectionsSetup, L("Setup"), url: "App/Inspections/Setup", icon: "fa fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Inspections))))

                                   .AddItem(new MenuItemDefinition(AppPageNames.Common.Incidents, L("IncidentManagement"), icon: "fas fa-exclamation-circle", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Incidents), featureDependency: new SimpleFeatureDependency(AppFeatures.IncidentsManagement))
                                   .AddItem(new MenuItemDefinition(AppPageNames.Common.Incidents, L("Home"), url: "App/Incidents", icon: "fas fa-exclamation", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Incidents), featureDependency: new SimpleFeatureDependency(AppFeatures.IncidentsManagement)))
                                   .AddItem(new MenuItemDefinition(AppPageNames.Common.IncidentDashboard, L("Dashboard"), url: "App/Incidents/Dashboard", icon: "fas fa-tachometer-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Incidents)))
                                   .AddItem(new MenuItemDefinition(AppPageNames.Common.IncidentsSetup, L("Setup"), url: "App/Incidents/Setup", icon: "fa fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Incidents))))

                         .AddItem(new MenuItemDefinition(AppPageNames.Application.InternalAudit, L("AuditManagement"), icon: "fas fa-clipboard-check", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditSchedules), featureDependency: new SimpleFeatureDependency(AppFeatures.AuditManagement))

                                                                       //       .AddItem(new MenuItemDefinition(AppPageNames.Common.LTAuditCriterias, L("LTAuditCriterias"), url: "App/LTAuditCriterias", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_TblQMSAuditCriterias)))
                                                                       //       .AddItem(new MenuItemDefinition(AppPageNames.Common.ChecklistDetails, L("ChecklistMasters"), url: "App/ChecklistDetails", icon: "fas fa-list", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ChecklistDetails)))
                                                                       .AddItem(new MenuItemDefinition(AppPageNames.Common.InternalAuditSchedules, L("Home"), url: "App/InternalAuditSchedules", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditSchedules)))

                         .AddItem(new MenuItemDefinition(AppPageNames.Common.InternalAuditSchedulesDashboard, L("Dashboard"), url: "App/InternalAuditSchedules/Dashboard", icon: "fas fa-tachometer-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditSchedules)))

                         .AddItem(new MenuItemDefinition("AuditIntelligentHub", L("AuditIntelligentHub"), url: "App/InternalAuditSchedules/IntelligentHub", icon: "fas fa-brain", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditSchedules)))

                         .AddItem(new MenuItemDefinition(AppPageNames.Application.AuditSetup, L("Setup"), url: "App/InternalAuditSchedules/Setup", icon: "fa fa-wrench")))

                          //   .AddItem(new MenuItemDefinition(AppPageNames.Common.InternalAuditPlans, L("InternalAuditPlans"), url: "App/InternalAuditPlans", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditPlans))))
                          //.AddItem(new MenuItemDefinition(AppPageNames.Application.InternalAuditChecklistMaster, L("InternalAuditChecklistMaster"), url: "App/ContextOfOrganization", icon: "fas fa-bomb", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditPlans))))

                          .AddItem(new MenuItemDefinition(AppPageNames.Application.MRM, L("Meetings"), icon: "fas fa-users", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementReviews), featureDependency: new SimpleFeatureDependency(AppFeatures.MeetingManagement))
                                                                           .AddItem(new MenuItemDefinition(AppPageNames.Common.ManagementReviews, L("Home"), url: "App/ManagementReviews", icon: "fas fa-home", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementReviews)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.ManagementReviewDashboard, L("Dashboard"), url: "App/ManagementReviews/Dashboard", icon: "fas fa-tachometer-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementReviews)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Application.MeetingSetup, L("Setup"), url: "App/ManagementReviews/Setup", icon: "fa fa-wrench"))

                          //.AddItem(new MenuItemDefinition(AppPageNames.Application.QHSE, L("HSEMains"), icon: "fas fa-monitor-heart-rate", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_HSEMains))

                          //.AddItem(new MenuItemDefinition(AppPageNames.Common.HSEMains, L("Dashboard"), url: "App/HSEMains", icon: "fas fa-heart-rate", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_HSEMains)))
                          //.AddItem(new MenuItemDefinition(AppPageNames.Application.QHSESetup, L("Setup"), url: "App/HSEMains/Setup", icon: "fa fa-wrench"))
                          );

            //.AddItem(new MenuItemDefinition(AppPageNames.Common.LTMonitoringFrequencies, L("MonitoringFrequencies"), url: "App/LTMonitoringFrequencies", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_LTMonitoringFrequencies)))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.MRMAgendas, L("MeetingAgenda"), url: "App/MeetingAgendas", icon: "fa fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_MeetingAgendas)))

            //////  End Of QMS ////////////////////////////////////////////////////
            ///

            ////           FSMS                      //////////////////////////////

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.FSMS, L("FSMS"), icon: "flaticon-settings")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.FSMSPlanning, L("FSMSPlanning"), icon: "flaticon-settings")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.FSMSTeamIdentification, L("FSMSTeamIdentification"), icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.RawMaterialsCharacteristics, L("RawMaterialsCharacteristics"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.IngredientsCharacteristics, L("IngredientsCharacteristics"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.ProductContactMaterialCharacteristics, L("ProductContactMaterialCharacteristics"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.EndProductCharacteristics, L("EndProductCharacteristics"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.FSMSProcessIdentification, L("ProductContactMaterialCharacteristics"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.FSMSProcessFlowChart, L("FSMSProcessFlowChart"), url: "App/ContextOfOrganization", icon: "fas fa-building")))

            // .AddItem(new MenuItemDefinition(AppPageNames.Application.FSMSPRP, L("FSMSPRP"), icon: "flaticon-settings")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.PRPMasterPlanning, L("PRPMasterPlanning"), icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.PRPMonitoring, L("PRPMonitoring"), url: "App/ContextOfOrganization", icon: "fas fa-building")
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.GlassBrittleplasticKnifeCheck, L("GlassBrittleplasticKnifeCheck"), url: "App/ContextOfOrganization", icon: "fas fa-building")
            //  .AddItem(new MenuItemDefinition(AppPageNames.Application.GlassBrittleplasticKnifeCheck, L("GlassBrittleplasticKnifeCheck"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.GlassBrittleplasticKnifeCheck, L("GlassBrittleplasticKnifeCheck"), url: "App/ContextOfOrganization", icon: "fas fa-building")))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.PersonalHygiene, L("PersonalHygiene"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.CleaningandDisinfectingCheck, L("CleaningandDisinfectingCheck"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.PreOperationalCheck, L("PreOperationalCheck"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.PostOperationalCheck, L("PostOperationalCheck"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.PestControl, L("PestControl"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.IncomingVehicleInspection, L("IncomingVehicleInspection"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.OutgoingVehicleInspection, L("OutgoingVehicleInspection"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.EmployeeIllnessRecord, L("EmployeeIllnessRecord"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.StockRotation, L("StockRotation"), url: "App/ContextOfOrganization", icon: "fas fa-building")))

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.PRPVerification, L("PRPVerification"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.PRPVerificationLogs, L("PRPVerificationLogs"), url: "App/ContextOfOrganization", icon: "fas fa-building")))

            // .AddItem(new MenuItemDefinition(AppPageNames.Application.FSMSHazardControl, L("FSMSHazardControl"), icon: "flaticon-settings")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.GeneralFoodSafetyHazardDatabase, L("GeneralFoodSafetyHazardDatabase"), icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.FoodSafetyHazardIdentification, L("FoodSafetyHazardIdentification"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.FSMSHazardAssessment, L("FSMSHazardAssessment"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.CCPOPRPIdentification, L("CCPOPRPIdentification"), url: "App/ContextOfOrganization", icon: "fas fa-building")))

            //  .AddItem(new MenuItemDefinition(AppPageNames.Application.CCPManagement, L("CCPManagement"), icon: "flaticon-settings")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.CCPPlan, L("CCPPlan"), icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.CCPMonitoring, L("CCPMonitoring"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.CCPVerification, L("CCPVerification"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.CCPValidation, L("CCPValidation"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.CCPVerificationLog, L("CCPVerificationLog"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.CCPValidationLog, L("CCPValidationLog"), url: "App/ContextOfOrganization", icon: "fas fa-building")))

            //    .AddItem(new MenuItemDefinition(AppPageNames.Application.OPRPManagement, L("OPRPManagement"), icon: "flaticon-settings")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.OPRPPlan, L("OPRPPlan"), icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.OPRPMonitoring, L("OPRPMonitoring"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.OPRPVerification, L("OPRPVerification"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.OPRPValidation, L("OPRPValidation"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.OPRPVerificationLog, L("OPRPVerificationLog"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.OPRPValidationLog, L("OPRPValidationLog"), url: "App/ContextOfOrganization", icon: "fas fa-building")))

            //          .AddItem(new MenuItemDefinition(AppPageNames.Application.Recall, L("Recall"), icon: "flaticon-settings")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.MockRecallPlan, L("MockRecallPlan"), icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.MockRecallExercise, L("MockRecallExercise"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.ActualProductRecall, L("ActualProductRecall"), url: "App/ContextOfOrganization", icon: "fas fa-building"))))                 

            //////  End Of FSMS ////////////////////////////////////////////////////
            ///

            ////           HSE                      //////////////////////////////

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.HSE, L("HSE"), icon: "flaticon-settings")

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.HSEPlanning, L("HSEPlanning"), icon: "fas fa-building")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.AspectImpactAssessment, L("AspecImpactAssessment"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.HazardandRiskAssessment, L("HazardandRiskAssessment"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.AspectReassessment, L("AspectReassessment"), url: "App/ContextOfOrganization", icon: "fas fa-building"))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.HazardReassessment, L("HazardReassessment"), url: "App/ContextOfOrganization", icon: "fas fa-building")))

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.WasteManagement, L("WasteManagement"), icon: "fas fa-bomb")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.AirEmissionProfile, L("AirEmissionProfile"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.WaterWasteProfile, L("WaterWasteProfile"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.SolidWasteProfile, L("SolidWasteProfile"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.AirEmissionProfile, L("AirEmissionProfile"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.WaterWasteProfile, L("WaterWasteProfile"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.SolidWasteProfile, L("SolidWasteProfile"), url: "App/ContextOfOrganization", icon: "fas fa-bomb")))

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.HSEOperations, L("HSEOperations"), icon: "fas fa-child")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.PlanningEmergency, L("PlanningEmergency"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.TestingEmergency, L("TestingEmergency"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.ActualEmergency, L("ActualEmergency"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.WorkPermit, L("WorkPermit"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.HazardousMaterial, L("HazardousMaterial"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.MaterialSafetyDataSheet, L("MaterialSafetyDataSheet"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.PPEMaster, L("PPEMaster"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.PPEInspection, L("PPEInspection"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.PPEProcess, L("PPEProcess"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.AccidentIncident, L("AccidentIncident"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.CalculateLTRTARASR, L("CalculateLTRTARASR"), url: "App/ContextOfOrganization", icon: "fas fa-bomb")))

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.PerformanceEvaluation, L("PerformanceEvaluation"), icon: "fas fa-tv")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.HSEChecklist, L("HSEChecklist"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.HSEInspection, L("HSEInspection"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))))

            //////  End Of HSE ////////////////////////////////////////////////////

            ////           ISMS                      //////////////////////////////

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.ISMS, L("ISMS"), icon: "flaticon-settings")

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.ISMSAssets, L("ISMSAssets"), icon: "fas fa-building")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.InformationAssetRegister, L("InformationAssetRegister"), url: "App/ContextOfOrganization", icon: "fas fa-building")))

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.ISMSRisk, L("ISMSRisk"), icon: "fas fa-bomb")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.RiskRegister, L("RiskRegister"), icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.RiskTreatmentPlan, L("RiskTreatmentPlan"), icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.RiskReassessment, L("RiskReassessment"), icon: "fas fa-bomb"))
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.SecurityOverrideAcceptanceofResidualRisks, L("SecurityOverrideAcceptanceofResidualRisks"), url: "App/ContextOfOrganization", icon: "fas fa-bomb")))

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.ISMSControls, L("ISMSControls"), icon: "fas fa-child")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.StatementofApplicability, L("StatementofApplicability"), url: "App/ContextOfOrganization", icon: "fas fa-bomb")))

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.ISMSIncidents, L("ISMSIncidents"), icon: "fas fa-tv")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.InformationSecurityIncidents, L("InformationSecurityIncidents"), url: "App/ContextOfOrganization", icon: "fas fa-bomb"))))

            //////  End Of ISMS ////////////////////////////////////////////////////

            //    .AddItem(new MenuItemDefinition(AppPageNames.Application.Master,L("Master"), icon: "flaticon-interface-8")
            //    .AddItem(new MenuItemDefinition(AppPageNames.Application.QMS, L("QMS"), icon: "flaticon-settings")
            //    .AddItem(new MenuItemDefinition(AppPageNames.Application.ContextOfOrganization, L("ContextOfOrganization"), icon: "flaticon-settings")
            //   .AddItem(new MenuItemDefinition(AppPageNames.Application.IssuesType,L("IssueTypes"),url: "App/IssueTypes", icon: "flaticon-suitcase",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalIssues)))
            //   .AddItem(new MenuItemDefinition(AppPageNames.Application.IssuesCategory,L("IssueCategories"),url: "App/IssueCategories", icon: "flaticon-users",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IssueCategories))))

            //    .AddItem(new MenuItemDefinition(AppPageNames.Common.InterestedParties,L("InterestedParties"),url: "App/InterestedParties",icon: "flaticon-more",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InterestedParties))))

            //      .AddItem(new MenuItemDefinition(AppPageNames.Application.AuditManagement, L("AuditManagement"), icon: "flaticon-map")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.AuditType, L("LTAuditTypes"), url: "App/LTAuditTypes", icon: "flaticon-suitcase", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_LTAuditTypes)))
            //      .AddItem(new MenuItemDefinition(AppPageNames.Application.AuditCriteria, L("LTAuditCriterias"), url: "App/LTAuditCriterias", icon: "flaticon-suitcase", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_TblQMSAuditCriterias)))
            //    .AddItem(new MenuItemDefinition(AppPageNames.Common.ChecklistDetails, L("ChecklistMasters"), url: "App/ChecklistDetails", icon: "flaticon-suitcase", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ChecklistDetails))))

            //      .AddItem(new MenuItemDefinition(AppPageNames.Application.DocumentManagement, L("DocumentManagement"), icon: "flaticon-map")
            //       .AddItem(new MenuItemDefinition(AppPageNames.Common.DisposalMethods, L("DisposalMethods"), url: "App/DisposalMethods", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DisposalMethods)))
            //    .AddItem(new MenuItemDefinition(AppPageNames.Common.MediaTypes, L("MediaTypes"), url: "App/MediaTypes", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_MediaTypes)))
            //          .AddItem(new MenuItemDefinition(AppPageNames.Common.DocumentTypes, L("DocumentTypes"), url: "App/DocumentTypes", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentTypes))))

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.ManagementReview, L("ManagementReview"), icon: "flaticon-map")
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.LTMeetingTypes, L("LTMeetingTypes"), url: "App/LTMeetingTypes", icon: "flaticon-suitcase", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalIssues))))

            //     .AddItem(new MenuItemDefinition(AppPageNames.Application.General, L("General"), icon: "flaticon-map")
            //    .AddItem(new MenuItemDefinition(AppPageNames.Common.ManagementSystemTypes, L("ManagementSystemTypes"), url: "App/ManagementSystemTypes", icon: "flaticon-suitcase", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalIssues)))
            //  .AddItem(new MenuItemDefinition(AppPageNames.Common.LTMonitoringFrequencies, L("LTMonitoringFrequencies"), url: "App/LTMonitoringFrequencies", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_LTMonitoringFrequencies)))
            // .AddItem(new MenuItemDefinition(AppPageNames.Common.IncidentCategories,L("IncidentCategories"),url: "App/IncidentCategories",icon: "flaticon-more",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentCategories)))
            // .AddItem(new MenuItemDefinition(AppPageNames.Common.ObjectiveHints,L("ObjectiveHints"),url: "App/ObjectiveHints",icon: "flaticon-more",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ObjectiveHints))))

            ////           FSMS                      //////////////////////////////

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.FSMS, L("FSMS"), icon: "flaticon-settings")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.FSMSPlanning, L("FSMSPlanning"), icon: "flaticon-settings")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.CompositionUnit, L("CompositionUnit"), icon: "fas fa-building", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblFSConditions))))

            // .AddItem(new MenuItemDefinition(AppPageNames.Application.FSMSPRP, L("FSMSPRP"), icon: "flaticon-settings")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.PRPMonitoring, L("PRPMonitoring"), icon: "fas fa-building")
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.CleaningandDisinfectingCheck, L("CleaningandDisinfectingCheck"), icon: "fas fa-building")
            //  .AddItem(new MenuItemDefinition(AppPageNames.Application.Items, L("TblFSItems"), url: "App/TblFSItems", icon: "fas fa-building", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblFSItems)))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.Conditions, L("TblFSConditions"), url: "App/TblFSConditions", icon: "fas fa-building", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblFSConditions))))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.PreOperationalCheck, L("PreOperationalCheck"), url: "App/TblPreOperationalCheck", icon: "fas fa-building", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblPreOperationalChecks)))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.PostOperationalCheck, L("PostOperationalCheck"), url: "App/TblPostOperationalCheck", icon: "fas fa-building", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblPostOperationalChecks)))
            // .AddItem(new MenuItemDefinition(AppPageNames.Application.PreRequisiteprogram, L("PreRequisiteprogram"), url: "App/TblPreRequisiteprogram", icon: "fas fa-building", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblPreRequisitePrograms))))

            //.AddItem(new MenuItemDefinition(AppPageNames.Application.PRPCategory, L("PRPCategories"), url: "App/TblFSPRPCategories", icon: "fas fa-building", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblFSPRPCategories))))

            //          .AddItem(new MenuItemDefinition(AppPageNames.Application.Recall, L("Recall"), icon: "flaticon-settings")
            //.AddItem(new MenuItemDefinition(AppPageNames.Application.Unit, L("Unit"), url: "App/TblFSUnits", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEHealthRisks)))))

            //////  End Of FSMS ////////////////////////////////////////////////////
            ///

            ////           HSE                      //////////////////////////////

            //                          .AddItem(new MenuItemDefinition(AppPageNames.Application.HSE, L("HSE"), icon: "flaticon-settings")

            //                          .AddItem(new MenuItemDefinition(AppPageNames.Application.HSEPlanning, L("HSEPlanning"), icon: "fas fa-building")
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEHealthRisks, L("HealthRisk"), url: "App/TblHSEHealthRisks", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEHealthRisks)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEEnvironmentalAspects, L("AspectType"), url: "App/TblHSEEnvironmentalAspects", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEnvironmentalAspects)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEEnvironmentalImpacts, L("ImpactType"), url: "App/TblHSEEnvironmentalImpacts", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEnvironmentalImpacts)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEAspectConditions, L("AspectCondition"), url: "App/TblHSEAspectConditions", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEAspectConditions)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEAspectSources, L("AspectSource"), url: "App/TblHSEAspectSources", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEAspectSources)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEAspectSituations, L("AspectSituation"), url: "App/TblHSEAspectSituations", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEAspectSituations)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEHazardCategories, L("HazardCategory"), url: "App/TblHSEHazardCategories", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEHazardCategories)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEHazardSubCategories, L("HazardSubCategory"), url: "App/TblHSEHazardSubCategories", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEHazardSubCategories)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEProposedControlTypes, L("ProposedControlType"), url: "App/TblHSEProposedControlTypes", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEProposedControlTypes)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEOperationControlTypes, L("OperationControlType"), url: "App/TblHSEOperationControlTypes", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEOperationControlTypes)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEHazardConditions, L("HazardCondition"), url: "App/TblHSEHazardConditions", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEHazardConditions)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEHazardSources, L("HazardSource"), url: "App/TblHSEHazardSources", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEHazardSources)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEHazardSituations, L("HazardSituation"), url: "App/TblHSEHazardSituations", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEAspectSituations))))

            //                          .AddItem(new MenuItemDefinition(AppPageNames.Application.WasteManagement, L("WasteManagement"), icon: "fas fa-bomb")
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEAirEmissionCompositions, L("AirEmissionComposition"), url: "App/TblHSEAirEmissionCompositions", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEAirEmissionCompositions)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEAirEmissionAdditionalControls, L("AirEmissionAdditionalControl"), url: "App/TblHSEAirEmissionAdditionalControls", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEAirEmissionAdditionalControls)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEWaterWasteCompositions, L("WaterWasteComposition"), url: "App/TblHSEWaterWasteCompositions", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEWaterWasteCompositions)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEWaterWasteAdditionalControls, L("WaterWasteAdditionalControl"), url: "App/TblHSEWaterWasteAdditionalControls", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEWaterWasteAdditionalControls)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSEWaterWasteUnits, L("WaterWasteUnit"), url: "App/TblHSEWaterWasteUnits", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEWaterWasteUnits)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSESolidWasteUnits, L("SolidWasteUnit"), url: "App/TblHSESolidWasteUnits", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSESolidWasteUnits)))
            //                          .AddItem(new MenuItemDefinition(AppPageNames.Common.HSESolidWasteTypes, L("SolidWasteType"), url: "App/TblHSESolidWasteTypes", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSESolidWasteTypes))))

            //                          .AddItem(new MenuItemDefinition(AppPageNames.Application.HSEOperations, L("HSEOperations"), icon: "fas fa-child")
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.HSEEmergencyContactCategories, L("EmergencyContactCategory"), url: "App/TblHSEEmergencyContactCategories", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyContactCategories)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.HSEEmergencyProbableConsequences, L("EmergencyProbableConsequence"), url: "App/TblHSEEmergencyProbableConsequences", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyProbableConsequences)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.HSEEmergencyProbableOccurrences, L("EmergencyProbableOccurrence"), url: "App/TblHSEEmergencyProbableOccurrences", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyProbableOccurrences)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.HSEEmergencyImpactMagnitudes, L("EmergencyImpactMagnitude"), url: "App/TblHSEEmergencyImpactMagnitudes", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyImpactMagnitudes)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.HSEEmergencyTypes, L("EmergencyType"), url: "App/TblHSEEmergencyTypes", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyTypes)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.HSEEmergencyControlTypes, L("EmergencyControlType"), url: "App/TblHSEEmergencyControlTypes", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyControlTypes)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.HSEEmployeeCategories, L("EmployeeCategory"), url: "App/TblHSEEmployeeCategories", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmployeeCategories)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.HSEWorkPermitTypes, L("WorkPermitType"), url: "App/TblHSEWorkPermitTypes", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEWorkPermitTypes)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.HSESpecialInstructions, L("SpecialInstruction"), url: "App/TblHSESpecialInstructions", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSESpecialInstructions)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.HSEMSDSTypes, L("MSDSType"), url: "App/TblHSEMSDSTypes", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEMSDSTypes)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.HSEIncidentCategories, L("IncidentCategory"), url: "App/TblHSEIncidentCategories", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEIncidentCategories)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.HSEEmergencyContactLists, L("EmergencyContactList"), url: "App/TblHSEEmergencyContactLists", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyContactLists)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.HSEEmergencyResponseTeams, L("EmergencyResponseTeam"), url: "App/TblHSEEmergencyResponseTeams", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyResponseTeams)))))

            //////  End Of HSE ////////////////////////////////////////////////////

            // .AddItem(new MenuItemDefinition(AppPageNames.Application.ISMS, L("ISMS"), icon: "flaticon-settings")
            // .AddItem(new MenuItemDefinition(AppPageNames.Common.AssetCategories, L("AssetCategory"), url: "App/TblITAssetCategories", icon: "flaticon-settings", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblITAssetCategories)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.AssetSubCategories, L("AssetSubCategory"), url: "App/TblITAssetSubCategories", icon: "flaticon-suitcase", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblITAssetSubCategories)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.ITIncidentCategories, L("ITIncidentCategory"), url: "App/TblITIncidentCategories", icon: "flaticon-users", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblITIncidentCategories)))
            //.AddItem(new MenuItemDefinition(AppPageNames.Common.ITIncidentSubCategories, L("ITIncidentSubCategory"), url: "App/TblITIncidentSubCategories", icon: "flaticon-tabs", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblITIncidentSubCategories))))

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