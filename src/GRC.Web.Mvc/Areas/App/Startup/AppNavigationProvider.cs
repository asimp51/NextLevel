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
                .AddItem(new MenuItemDefinition(AppPageNames.Host.Dashboard, L("Dashboard"), url: "App/HostDashboard", icon: "fas fa-chart-line", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Host_Dashboard)))
                //.AddItem(new MenuItemDefinition(
                //        AppPageNames.Common.KPICategories,
                //        L("KPICategories"),
                //        url: "App/KPICategories",
                //        icon: "flaticon-more",
                //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_KPICategories)
                //    )
                //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.RecordGroupTypes,
                         //        L("RecordGroupTypes"),
                         //        url: "App/RecordGroupTypes",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_RecordGroupTypes)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.FormFiles,
                         //        L("FormFiles"),
                         //        url: "App/FormFiles",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_FormFiles)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.FormEntries,
                         //        L("FormEntries"),
                         //        url: "App/FormEntries",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_FormEntries)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.RiskIdentifications,
                         //        L("RiskIdentifications"),
                         //        url: "App/RiskIdentifications",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_RiskIdentifications)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.RiskCategories,
                         //        L("RiskCategories"),
                         //        url: "App/RiskCategories",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_RiskCategories)
                         //    )
                         //)
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.TypeOfChanges,
                         //        L("TypeOfChanges"),
                         //        url: "App/TypeOfChanges",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TypeOfChanges)
                         //    )
                         //)

                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ApplicationReminders,
                         //                        L("ApplicationReminders"),
                         //                        url: "App/ApplicationReminders",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ApplicationReminders)
                         //                    )
                         //                )

                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ProjectFileWorkflows,
                         //                        L("ProjectFileWorkflows"),
                         //                        url: "App/ProjectFileWorkflows",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ProjectFileWorkflows)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.CalenderEvents,
                         //                        L("CalenderEvents"),
                         //                        url: "App/CalenderEvents",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_CalenderEvents)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.Weekdays,
                         //                        L("Weekdays"),
                         //                        url: "App/Weekdays",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Weekdays)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ProjectFiles,
                         //                        L("ProjectFiles"),
                         //                        url: "App/ProjectFiles",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ProjectFiles)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ProjectTags,
                         //                        L("ProjectTags"),
                         //                        url: "App/ProjectTags",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ProjectTags)
                         //                    )
                         //                )

                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TaskDependencies,
                         //                        L("TaskDependencies"),
                         //                        url: "App/TaskDependencies",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TaskDependencies)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TodoAssignees,
                         //                        L("TodoAssignees"),
                         //                        url: "App/TodoAssignees",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TodoAssignees)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ProjectAssignees,
                         //                        L("ProjectAssignees"),
                         //                        url: "App/ProjectAssignees",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ProjectAssignees)
                         //                    )
                         //                )

                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.RiskControls,
                         //                        L("RiskControls"),
                         //                        url: "App/RiskControls",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_RiskControls)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentResponces,
                         //                        L("IncidentResponces"),
                         //                        url: "App/IncidentResponces",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentResponces)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentFiles,
                         //                        L("IncidentFiles"),
                         //                        url: "App/IncidentFiles",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentFiles)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.SuggestedChanges,
                         //                        L("SuggestedChanges"),
                         //                        url: "App/SuggestedChanges",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SuggestedChanges)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.RiskMatrixes,
                         //                        L("RiskMatrixes"),
                         //                        url: "App/RiskMatrixes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_RiskMatrixes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.RiskMatrixes,
                         //                        L("RiskMatrixes"),
                         //                        url: "App/RiskMatrixes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_RiskMatrixes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.AnalyticsTwelveDetails,
                         //                        L("AnalyticsTwelveDetails"),
                         //                        url: "App/AnalyticsTwelveDetails",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AnalyticsTwelveDetails)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.AnalyticReports,
                         //                        L("AnalyticReports"),
                         //                        url: "App/AnalyticReports",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AnalyticReports)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.AnalyticsTwelveDetails,
                         //                        L("AnalyticsTwelveDetails"),
                         //                        url: "App/AnalyticsTwelveDetails",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AnalyticsTwelveDetails)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.AnalyticsTwelves,
                         //                        L("AnalyticsTwelves"),
                         //                        url: "App/AnalyticsTwelves",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AnalyticsTwelves)
                         //                    )
                         //                )

                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.AnalyticsTwelves,
                         //                        L("AnalyticsTwelves"),
                         //                        url: "App/AnalyticsTwelves",
                         //                        icon: "fas fa-analytics",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AnalyticsTwelves)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.AnalyticReportDetails,
                         //                        L("AnalyticReportDetails"),
                         //                        url: "App/AnalyticReportDetails",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AnalyticReportDetails)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.AnalyticReports,
                         //                        L("AnalyticReports"),
                         //                        url: "App/AnalyticReports",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AnalyticReports)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.AnayticsCategories,
                         //                        L("AnayticsCategories"),
                         //                        url: "App/AnayticsCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AnayticsCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentHarms,
                         //                        L("IncidentHarms"),
                         //                        url: "App/IncidentHarms",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentHarms)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.LinkedObjectives,
                         //                        L("LinkedObjectives"),
                         //                        url: "App/LinkedObjectives",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_LinkedObjectives)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.LinkedCorporateObjectives,
                         //                        L("LinkedCorporateObjectives"),
                         //                        url: "App/LinkedCorporateObjectives",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_LinkedCorporateObjectives)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentCosts,
                         //                        L("IncidentCosts"),
                         //                        url: "App/IncidentCosts",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentCosts)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.LinkedCorporateObjectives,
                         //                        L("LinkedCorporateObjectives"),
                         //                        url: "App/LinkedCorporateObjectives",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_LinkedCorporateObjectives)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.CorporateObjectives,
                         //                        L("CorporateObjectives"),
                         //                        url: "App/CorporateObjectives",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_CorporateObjectives)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.KeyResults,
                         //                        L("KeyResults"),
                         //                        url: "App/KeyResults",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_KeyResults)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentResponces,
                         //                        L("IncidentResponces"),
                         //                        url: "App/IncidentResponces",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentResponces)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentUnsafePractices,
                         //                        L("IncidentUnsafePractices"),
                         //                        url: "App/IncidentUnsafePractices",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentUnsafePractices)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentUnsafeWorkplaces,
                         //                        L("IncidentUnsafeWorkplaces"),
                         //                        url: "App/IncidentUnsafeWorkplaces",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentUnsafeWorkplaces)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentInjuryTreatments,
                         //                        L("IncidentInjuryTreatments"),
                         //                        url: "App/IncidentInjuryTreatments",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentInjuryTreatments)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentinjuryNatures,
                         //                        L("IncidentinjuryNatures"),
                         //                        url: "App/IncidentinjuryNatures",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentinjuryNatures)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentInjusryBodyParts,
                         //                        L("IncidentInjusryBodyParts"),
                         //                        url: "App/IncidentInjusryBodyParts",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentInjusryBodyParts)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentInjuries,
                         //                        L("IncidentInjuries"),
                         //                        url: "App/IncidentInjuries",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentInjuries)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentVehicleDamages,
                         //                        L("IncidentVehicleDamages"),
                         //                        url: "App/IncidentVehicleDamages",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentVehicleDamages)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentVehicles,
                         //                        L("IncidentVehicles"),
                         //                        url: "App/IncidentVehicles",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentVehicles)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentAssaults,
                         //                        L("IncidentAssaults"),
                         //                        url: "App/IncidentAssaults",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentAssaults)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentPreventions,
                         //                        L("IncidentPreventions"),
                         //                        url: "App/IncidentPreventions",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentPreventions)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentUnsafePeoples,
                         //                        L("IncidentUnsafePeoples"),
                         //                        url: "App/IncidentUnsafePeoples",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentUnsafePeoples)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentUnsafeConditions,
                         //                        L("IncidentUnsafeConditions"),
                         //                        url: "App/IncidentUnsafeConditions",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentUnsafeConditions)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.Incidents,
                         //                        L("Incidents"),
                         //                        url: "App/Incidents",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Incidents)
                         //                    )
                         //                )

                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentEstimators,
                         //                        L("IncidentEstimators"),
                         //                        url: "App/IncidentEstimators",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentEstimators)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentCostHeads,
                         //                        L("IncidentCostHeads"),
                         //                        url: "App/IncidentCostHeads",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentCostHeads)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentOtherCosts,
                         //                        L("IncidentOtherCosts"),
                         //                        url: "App/IncidentOtherCosts",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentOtherCosts)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidendSubCosts,
                         //                        L("IncidendSubCosts"),
                         //                        url: "App/IncidendSubCosts",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidendSubCosts)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentCosts,
                         //                        L("IncidentCosts"),
                         //                        url: "App/IncidentCosts",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentCosts)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.Countries,
                         //                        L("Countries"),
                         //                        url: "App/Countries",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Countries)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.Currencies,
                         //                        L("Currencies"),
                         //                        url: "App/Currencies",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Currencies)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.SuggestedChanges,
                         //                        L("SuggestedChanges"),
                         //                        url: "App/SuggestedChanges",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_SuggestedChanges)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.PossibleCauses,
                         //                        L("PossibleCauses"),
                         //                        url: "App/PossibleCauses",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_PossibleCauses)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.EnvironmentConditions,
                         //                        L("EnvironmentConditions"),
                         //                        url: "App/EnvironmentConditions",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_EnvironmentConditions)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentTreatments,
                         //                        L("IncidentTreatments"),
                         //                        url: "App/IncidentTreatments",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentTreatments)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentClassifications,
                         //                        L("IncidentClassifications"),
                         //                        url: "App/IncidentClassifications",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentClassifications)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.InjuryClassifications,
                         //                        L("InjuryClassifications"),
                         //                        url: "App/InjuryClassifications",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InjuryClassifications)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.BodyParts,
                         //                        L("BodyParts"),
                         //                        url: "App/BodyParts",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_BodyParts)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.InjuryNatures,
                         //                        L("InjuryNatures"),
                         //                        url: "App/InjuryNatures",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InjuryNatures)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.EventSubCategories,
                         //                        L("EventSubCategories"),
                         //                        url: "App/EventSubCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_EventSubCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentCostHeads,
                         //                        L("IncidentCostHeads"),
                         //                        url: "App/IncidentCostHeads",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentCostHeads)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentCategories,
                         //                        L("IncidentCategories"),
                         //                        url: "App/IncidentCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentTreatments,
                         //                        L("IncidentTreatments"),
                         //                        url: "App/IncidentTreatments",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentTreatments)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentAnalysises,
                         //                        L("IncidentAnalysises"),
                         //                        url: "App/IncidentAnalysises",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentAnalysises)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.Incidents,
                         //                        L("Incidents"),
                         //                        url: "App/Incidents",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Incidents)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentSubCategories,
                         //                        L("IncidentSubCategories"),
                         //                        url: "App/IncidentSubCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentSubCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.IncidentCategories,
                         //                        L("IncidentCategories"),
                         //                        url: "App/IncidentCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.HSECategories,
                         //                        L("HSECategories"),
                         //                        url: "App/HSECategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_HSECategories)
                         //                    )
                         //                )
                         ////.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.HSESubs,
                         //                        L("HSESubs"),
                         //                        url: "App/HSESubs",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_HSESubs)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.HSEMains,
                         //                        L("HSEMains"),
                         //                        url: "App/HSEMains",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_HSEMains)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.HSESites,
                         //                        L("HSESites"),
                         //                        url: "App/HSESites",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_HSESites)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.HSECategories,
                         //                        L("HSECategories"),
                         //                        url: "App/HSECategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_HSECategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.FiveWhies,
                         //                        L("FiveWhies"),
                         //                        url: "App/FiveWhies",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_FiveWhies)
                         //                    )
                         //                )

                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.DocumentProcesses,
                         //                        L("DocumentProcesses"),
                         //                        url: "App/DocumentProcesses",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentProcesses)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.DocumentActivities,
                         //                        L("DocumentActivities"),
                         //                        url: "App/DocumentActivities",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentActivities)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.DocumentActivities,
                         //                        L("DocumentActivities"),
                         //                        url: "App/DocumentActivities",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentActivities)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.DocumentProcesses,
                         //                        L("DocumentProcesses"),
                         //                        url: "App/DocumentProcesses",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentProcesses)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.AuditFindings,
                         //                        L("AuditFindings"),
                         //                        url: "App/AuditFindings",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AuditFindings)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ContextImpacts,
                         //                        L("ContextImpacts"),
                         //                        url: "App/ContextImpacts",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ContextImpacts)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TaskPriorities,
                         //                        L("TaskPriorities"),
                         //                        url: "App/TaskPriorities",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TaskPriorities)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TaskStatuses,
                         //                        L("TaskStatuses"),
                         //                        url: "App/TaskStatuses",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TaskStatuses)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.InterestedParties,
                         //                        L("InterestedParties"),
                         //                        url: "App/InterestedParties",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InterestedParties)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblQMSIssueTypes,
                         //                        L("TblQMSIssueTypes"),
                         //                        url: "App/TblQMSIssueTypes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblQMSIssueTypes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblQMSIssueCategories,
                         //                        L("TblQMSIssueCategories"),
                         //                        url: "App/TblQMSIssueCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblQMSIssueCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ProjectBudgets,
                         //                        L("ProjectBudgets"),
                         //                        url: "App/ProjectBudgets",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ProjectBudgets)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.AuditFindings,
                         //                        L("AuditFindings"),
                         //                        url: "App/AuditFindings",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AuditFindings)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.Goals,
                         //                        L("Goals"),
                         //                        url: "App/Goals",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Goals)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.RequiredResouses,
                         //                        L("RequiredResouses"),
                         //                        url: "App/RequiredResouses",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_RequiredResouses)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ProjectSubTypes,
                         //                        L("ProjectSubTypes"),
                         //                        url: "App/ProjectSubTypes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ProjectSubTypes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ProjectTypes,
                         //                        L("ProjectTypes"),
                         //                        url: "App/ProjectTypes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ProjectTypes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ObjectiveLevels,
                         //                        L("ObjectiveLevels"),
                         //                        url: "App/ObjectiveLevels",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ObjectiveLevels)
                         //                    )
                         //                )

                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ManagementOfChanges,
                         //                        L("ManagementOfChanges"),
                         //                        url: "App/ManagementOfChanges",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementOfChanges)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.CorrectiveActionFiles,
                         //                        L("CorrectiveActionFiles"),
                         //                        url: "App/CorrectiveActionFiles",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_CorrectiveActionFiles)
                         //                    )
                         //                )

                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.CorrectiveActions,
                         //                        L("CorrectiveActions"),
                         //                        url: "App/CorrectiveActions",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_CorrectiveActions)
                         //                    )
                         //                )

                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.RiskHazardResponsibilties,
                         //                        L("RiskHazardResponsibilties"),
                         //                        url: "App/RiskHazardResponsibilties",
                         //                        icon: "flaticon-more", 
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_RiskHazardResponsibilties)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.RiskHazards,
                         //                        L("RiskHazards"),
                         //                        url: "App/RiskHazards",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_RiskHazards)
                         //                    )
                         //                )

                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.DocumentManagements,
                         //                        L("DocumentManagements"),
                         //                        url: "App/DocumentManagements",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentManagements)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.Weekdays,
                         //                        L("Weekdays"),
                         //                        url: "App/Weekdays",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Weekdays)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ProjectBudgets,
                         //                        L("ProjectBudgets"),
                         //                        url: "App/ProjectBudgets",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ProjectBudgets)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.RequiredResouses,
                         //                        L("RequiredResouses"),
                         //                        url: "App/RequiredResouses",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_RequiredResouses)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.Goals,
                         //                        L("Goals"),
                         //                        url: "App/Goals",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Goals)
                         //                    )
                         //                )

                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ApplicationCommentses,
                         //                        L("ApplicationCommentses"),
                         //                        url: "App/ApplicationCommentses",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ApplicationCommentses)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ApplicationCommentses,
                         //                        L("ApplicationCommentses"),
                         //                        url: "App/ApplicationCommentses",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ApplicationCommentses)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblTeamMembers,
                         //                        L("TblTeamMembers"),
                         //                        url: "App/TblTeamMembers",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblTeamMembers)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblTeams,
                         //                        L("TblTeams"),
                         //                        url: "App/TblTeams",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblTeams)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.Objectives,
                         //                        L("Objectives"),
                         //                        url: "App/Objectives",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Objectives)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.Objectives,
                         //                        L("Objectives"),
                         //                        url: "App/Objectives",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Objectives)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.KeyResults,
                         //                        L("KeyResults"),
                         //                        url: "App/KeyResults",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_KeyResults)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.Quarters,
                         //                        L("Quarters"),
                         //                        url: "App/Quarters",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Quarters)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.AgendaTasks,
                         //                        L("AgendaTasks"),
                         //                        url: "App/AgendaTasks",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AgendaTasks)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TaskAssignees,
                         //                        L("TaskAssignees"),
                         //                        url: "App/TaskAssignees",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TaskAssignees)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.Todolists,
                         //                        L("Todolists"),
                         //                        url: "App/Todolists",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Todolists)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ManagementReviewAgendas,
                         //                        L("ManagementReviewAgendas"),
                         //                        url: "App/ManagementReviewAgendas",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementReviewAgendas)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.MeetingAttendees,
                         //                        L("MeetingAttendees"),
                         //                        url: "App/MeetingAttendees",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_MeetingAttendees)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ManagementReviews,
                         //                        L("ManagementReviews"),
                         //                        url: "App/ManagementReviews",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementReviews)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.AuditQuestions,
                         //                        L("AuditQuestions"),
                         //                        url: "App/AuditQuestions",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AuditQuestions)
                         //                    )
                         //                )

                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ExternalIssueNegativeImpacts,
                         //                        L("ExternalIssueNegativeImpacts"),
                         //                        url: "App/ExternalIssueNegativeImpacts",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ExternalIssueNegativeImpacts)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ExternalIssuePositiveImpacts,
                         //                        L("ExternalIssuePositiveImpacts"),
                         //                        url: "App/ExternalIssuePositiveImpacts",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ExternalIssuePositiveImpacts)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.InternalIssueNegativeImpacts,
                         //                        L("InternalIssueNegativeImpacts"),
                         //                        url: "App/InternalIssueNegativeImpacts",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalIssueNegativeImpacts)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.InternalIssuePositiveImpacts,
                         //                        L("InternalIssuePositiveImpacts"),
                         //                        url: "App/InternalIssuePositiveImpacts",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalIssuePositiveImpacts)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ContextOfOrganizations,
                         //                        L("ContextOfOrganizations"),
                         //                        url: "App/ContextOfOrganizations",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ContextOfOrganizations)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ObjectiveResponsibilities,
                         //                        L("ObjectiveResponsibilities"),
                         //                        url: "App/ObjectiveResponsibilities",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ObjectiveResponsibilities)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.InternalAuditPlanChecklists,
                         //                        L("InternalAuditPlanChecklists"),
                         //                        url: "App/InternalAuditPlanChecklists",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditPlanChecklists)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ChecklistMasters,
                         //                        L("ChecklistMasters"),
                         //                        url: "App/ChecklistMasters",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ChecklistMasters)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.ChecklistDetails,
                         //                        L("ChecklistDetails"),
                         //                        url: "App/ChecklistDetails",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ChecklistDetails)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblITAssetRegisters,
                         //                        L("TblITAssetRegisters"),
                         //                        url: "App/TblITAssetRegisters",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblITAssetRegisters)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblQMSBreakdownCategories,
                         //                        L("TblQMSBreakdownCategories"),
                         //                        url: "App/TblQMSBreakdownCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblQMSBreakdownCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblQMSIncomingMaterialCategories,
                         //                        L("TblQMSIncomingMaterialCategories"),
                         //                        url: "App/TblQMSIncomingMaterialCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblQMSIncomingMaterialCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblQMSChangeTypes,
                         //                        L("TblQMSChangeTypes"),
                         //                        url: "App/TblQMSChangeTypes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblQMSChangeTypes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblQMSProductCategories,
                         //                        L("TblQMSProductCategories"),
                         //                        url: "App/TblQMSProductCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblQMSProductCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblQMSIssueTypes,
                         //                        L("TblQMSIssueTypes"),
                         //                        url: "App/TblQMSIssueTypes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblQMSIssueTypes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblQMSIssueCategories,
                         //                        L("TblQMSIssueCategories"),
                         //                        url: "App/TblQMSIssueCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblQMSIssueCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblQMSMediaTypes,
                         //                        L("TblQMSMediaTypes"),
                         //                        url: "App/TblQMSMediaTypes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblQMSMediaTypes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblQMSDocumentTypes,
                         //                        L("TblQMSDocumentTypes"),
                         //                        url: "App/TblQMSDocumentTypes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblQMSDocumentTypes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblQMSDocumentCategories,
                         //                        L("TblQMSDocumentCategories"),
                         //                        url: "App/TblQMSDocumentCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblQMSDocumentCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblQMSDisposalMethods,
                         //                        L("TblQMSDisposalMethods"),
                         //                        url: "App/TblQMSDisposalMethods",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblQMSDisposalMethods)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEHazardSituations,
                         //                        L("TblHSEHazardSituations"),
                         //                        url: "App/TblHSEHazardSituations",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEHazardSituations)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEHazardSources,
                         //                        L("TblHSEHazardSources"),
                         //                        url: "App/TblHSEHazardSources",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEHazardSources)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEHazardConditions,
                         //                        L("TblHSEHazardConditions"),
                         //                        url: "App/TblHSEHazardConditions",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEHazardConditions)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEOperationControlTypes,
                         //                        L("TblHSEOperationControlTypes"),
                         //                        url: "App/TblHSEOperationControlTypes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEOperationControlTypes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEProposedControlTypes,
                         //                        L("TblHSEProposedControlTypes"),
                         //                        url: "App/TblHSEProposedControlTypes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEProposedControlTypes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEHazardSubCategories,
                         //                        L("TblHSEHazardSubCategories"),
                         //                        url: "App/TblHSEHazardSubCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEHazardSubCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEHazardCategories,
                         //                        L("TblHSEHazardCategories"),
                         //                        url: "App/TblHSEHazardCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEHazardCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEAspectSituations,
                         //                        L("TblHSEAspectSituations"),
                         //                        url: "App/TblHSEAspectSituations",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEAspectSituations)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEAspectSources,
                         //                        L("TblHSEAspectSources"),
                         //                        url: "App/TblHSEAspectSources",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEAspectSources)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEAspectConditions,
                         //                        L("TblHSEAspectConditions"),
                         //                        url: "App/TblHSEAspectConditions",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEAspectConditions)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEEnvironmentalImpacts,
                         //                        L("TblHSEEnvironmentalImpacts"),
                         //                        url: "App/TblHSEEnvironmentalImpacts",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEnvironmentalImpacts)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEEnvironmentalAspects,
                         //                        L("TblHSEEnvironmentalAspects"),
                         //                        url: "App/TblHSEEnvironmentalAspects",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEnvironmentalAspects)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEHealthRisks,
                         //                        L("TblHSEHealthRisks"),
                         //                        url: "App/TblHSEHealthRisks",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEHealthRisks)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSESolidWasteTypes,
                         //                        L("TblHSESolidWasteTypes"),
                         //                        url: "App/TblHSESolidWasteTypes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSESolidWasteTypes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSESolidWasteUnits,
                         //                        L("TblHSESolidWasteUnits"),
                         //                        url: "App/TblHSESolidWasteUnits",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSESolidWasteUnits)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEWaterWasteUnits,
                         //                        L("TblHSEWaterWasteUnits"),
                         //                        url: "App/TblHSEWaterWasteUnits",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEWaterWasteUnits)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEWaterWasteAdditionalControls,
                         //                        L("TblHSEWaterWasteAdditionalControls"),
                         //                        url: "App/TblHSEWaterWasteAdditionalControls",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEWaterWasteAdditionalControls)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEWaterWasteCompositions,
                         //                        L("TblHSEWaterWasteCompositions"),
                         //                        url: "App/TblHSEWaterWasteCompositions",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEWaterWasteCompositions)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEAirEmissionUnits,
                         //                        L("TblHSEAirEmissionUnits"),
                         //                        url: "App/TblHSEAirEmissionUnits",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEAirEmissionUnits)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEAirEmissionAdditionalControls,
                         //                        L("TblHSEAirEmissionAdditionalControls"),
                         //                        url: "App/TblHSEAirEmissionAdditionalControls",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEAirEmissionAdditionalControls)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEAirEmissionCompositions,
                         //                        L("TblHSEAirEmissionCompositions"),
                         //                        url: "App/TblHSEAirEmissionCompositions",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEAirEmissionCompositions)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEWorkPermitStatuses,
                         //                        L("TblHSEWorkPermitStatuses"),
                         //                        url: "App/TblHSEWorkPermitStatuses",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEWorkPermitStatuses)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEEmergencyResponseTeams,
                         //                        L("TblHSEEmergencyResponseTeams"),
                         //                        url: "App/TblHSEEmergencyResponseTeams",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyResponseTeams)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEEmergencyContactLists,
                         //                        L("TblHSEEmergencyContactLists"),
                         //                        url: "App/TblHSEEmergencyContactLists",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyContactLists)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEIncidentCategories,
                         //                        L("TblHSEIncidentCategories"),
                         //                        url: "App/TblHSEIncidentCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEIncidentCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEMSDSTypes,
                         //                        L("TblHSEMSDSTypes"),
                         //                        url: "App/TblHSEMSDSTypes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEMSDSTypes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSESpecialInstructions,
                         //                        L("TblHSESpecialInstructions"),
                         //                        url: "App/TblHSESpecialInstructions",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSESpecialInstructions)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEWorkPermitTypes,
                         //                        L("TblHSEWorkPermitTypes"),
                         //                        url: "App/TblHSEWorkPermitTypes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEWorkPermitTypes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEEmployeeCategories,
                         //                        L("TblHSEEmployeeCategories"),
                         //                        url: "App/TblHSEEmployeeCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmployeeCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEEmergencyControlTypes,
                         //                        L("TblHSEEmergencyControlTypes"),
                         //                        url: "App/TblHSEEmergencyControlTypes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyControlTypes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEEmergencyTypes,
                         //                        L("TblHSEEmergencyTypes"),
                         //                        url: "App/TblHSEEmergencyTypes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyTypes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEEmergencyImpactMagnitudes,
                         //                        L("TblHSEEmergencyImpactMagnitudes"),
                         //                        url: "App/TblHSEEmergencyImpactMagnitudes",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyImpactMagnitudes)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEEmergencyProbableOccurrences,
                         //                        L("TblHSEEmergencyProbableOccurrences"),
                         //                        url: "App/TblHSEEmergencyProbableOccurrences",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyProbableOccurrences)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEEmergencyProbableConsequences,
                         //                        L("TblHSEEmergencyProbableConsequences"),
                         //                        url: "App/TblHSEEmergencyProbableConsequences",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyProbableConsequences)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblHSEEmergencyContactCategories,
                         //                        L("TblHSEEmergencyContactCategories"),
                         //                        url: "App/TblHSEEmergencyContactCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblHSEEmergencyContactCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblFSCompositionUnits,
                         //                        L("TblFSCompositionUnits"),
                         //                        url: "App/TblFSCompositionUnits",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblFSCompositionUnits)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblFSConditions,
                         //                        L("TblFSConditions"),
                         //                        url: "App/TblFSConditions",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblFSConditions)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblFSItems,
                         //                        L("TblFSItems"),
                         //                        url: "App/TblFSItems",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblFSItems)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblPreRequisitePrograms,
                         //                        L("TblPreRequisitePrograms"),
                         //                        url: "App/TblPreRequisitePrograms",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblPreRequisitePrograms)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblPostOperationalChecks,
                         //                        L("TblPostOperationalChecks"),
                         //                        url: "App/TblPostOperationalChecks",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblPostOperationalChecks)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblPreOperationalChecks,
                         //                        L("TblPreOperationalChecks"),
                         //                        url: "App/TblPreOperationalChecks",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblPreOperationalChecks)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblFSPRPCategories,
                         //                        L("TblFSPRPCategories"),
                         //                        url: "App/TblFSPRPCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblFSPRPCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblFSUnits,
                         //                        L("TblFSUnits"),
                         //                        url: "App/TblFSUnits",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblFSUnits)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblITIncidentSubCategories,
                         //                        L("TblITIncidentSubCategories"),
                         //                        url: "App/TblITIncidentSubCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblITIncidentSubCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblITAssetSubCategories,
                         //                        L("TblITAssetSubCategories"),
                         //                        url: "App/TblITAssetSubCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblITAssetSubCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblITAssetCategories,
                         //                        L("TblITAssetCategories"),
                         //                        url: "App/TblITAssetCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblITAssetCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblITIncidentCategories,
                         //                        L("TblITIncidentCategories"),
                         //                        url: "App/TblITIncidentCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblITIncidentCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblAssetSubCategories,
                         //                        L("TblAssetSubCategories"),
                         //                        url: "App/TblAssetSubCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblAssetSubCategories)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TblAssetCategories,
                         //                        L("TblAssetCategories"),
                         //                        url: "App/TblAssetCategories",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_TblAssetCategories)
                         //                    )
                         //                )

                         //     .AddItem(new MenuItemDefinition(AppPageNames.Common.DocumentManagements,L("DocumentManagements"),url: "App/DocumentManagements",icon: "flaticon-more",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentManagements)))
                         //   .AddItem(new MenuItemDefinition(AppPageNames.Common.ManagementReviews,L("ManagementReviews"),url: "App/ManagementReviews",icon: "flaticon-more",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementReviews)))

                         .AddItem(new MenuItemDefinition(AppPageNames.Host.Tenants, L("Tenants"), url: "App/Tenants", icon: "fas fa-user-cog", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Tenants)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Host.Editions, L("Editions"), url: "App/Editions", icon: "fas fa-window-frame", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Editions)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Tenant.Dashboard, L("Dashboard"), url: "App/TenantDashboard", icon: "fas fa-chart-line", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Tenant_Dashboard)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Common.MyApprovals, L("MyApprovals"), url: "App/ProjectFiles", icon: "fas fa-file-signature"))
                         .AddItem(new MenuItemDefinition(AppPageNames.Common.Administration, L("Administration"), icon: "fas fa-abacus")
                         .AddItem(new MenuItemDefinition(AppPageNames.Common.LTDesignations, L("LTDesignations"), url: "App/LTDesignations", icon: "fas fa-user-tie", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_LTDesignations)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Common.OrganizationUnits, L("OrganizationUnits"), url: "App/OrganizationUnits", icon: "fas fa-folder-tree", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_OrganizationUnits)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Common.Roles, L("Roles"), url: "App/Roles", icon: "fas fa-suitcase", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Roles)))
                          .AddItem(new MenuItemDefinition(AppPageNames.Common.Users, L("Users"), url: "App/Users", icon: "fas fa-users", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Users)))
                         //.AddItem(new MenuItemDefinition(
                         //        AppPageNames.Common.KPIEntries,
                         //        L("KPIEntries"),
                         //        url: "App/KPIEntries",
                         //        icon: "flaticon-more",
                         //        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_KPIEntries)
                         //    )
                         //)

                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TodoPriorities,
                         //                        L("TodoPriorities"),
                         //                        url: "App/TodoPriorities",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_TodoPriorities)
                         //                    )
                         //                )
                         //.                AddItem(new MenuItemDefinition(
                         //                        AppPageNames.Common.TodoStatuses,
                         //                        L("TodoStatuses"),
                         //                        url: "App/TodoStatuses",
                         //                        icon: "flaticon-more",
                         //                        permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_TodoStatuses)
                         //                    )
                         //                )

                         .AddItem(new MenuItemDefinition(AppPageNames.Common.Languages, L("Languages"), url: "App/Languages", icon: "fas fa-language", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Languages)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Common.AuditLogs, L("AuditLogs"), url: "App/AuditLogs", icon: "fas fa-folder-open", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_AuditLogs)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Tenant.SubscriptionManagement, L("Subscription"), url: "App/SubscriptionManagement", icon: "fas fa-repeat", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Tenant_SubscriptionManagement)))
                          .AddItem(new MenuItemDefinition(AppPageNames.Tenant.Settings, L("Settings"), url: "App/Settings", icon: "fas fa-cog", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Tenant_Settings)))
                           // .AddItem(new MenuItemDefinition(AppPageNames.Common.Elsa,L("Workflows"), url: "/Workflows",icon: "flaticon-map",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Workflows))))

                           //.AddItem(new MenuItemDefinition(AppPageNames.Common.UiCustomization,L("VisualSettings"), url: "App/UiCustomization",icon: "flaticon-medical",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_UiCustomization)))
                           .AddItem(new MenuItemDefinition(AppPageNames.Common.WebhookSubscriptions, L("WebhookSubscriptions"), url: "App/WebhookSubscription", icon: "fas fa-globe", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_WebhookSubscription))))

                          // .AddItem(new MenuItemDefinition(AppPageNames.Common.DynamicEntityParameters,L("DynamicParameters"), icon: "flaticon-interface-8"))
                          // .AddItem(new MenuItemDefinition(AppPageNames.Common.DynamicParameters, L("Definitions"),url: "App/DynamicParameter",icon: "flaticon-map",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_DynamicParameters)))
                          //  .AddItem(new MenuItemDefinition(AppPageNames.Common.EntityDynamicParameters, L("EntityDynamicParameters"),url: "App/EntityDynamicParameter",icon: "flaticon-map",permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_EntityDynamicParameters))))

                          .AddItem(new MenuItemDefinition(AppPageNames.Host.Settings, L("Settings"), url: "App/HostSettings", icon: "fas fa-cog", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_Host_Settings)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.OrganizationalCharts, L("OrganizationalCharts"), url: "App/OrganizationalCharts", icon: "fas fa-sitemap", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_OrganizationalCharts)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.AnalyticsTwelves, L("AnalyticsTwelves"), url: "App/AnalyticsTwelves", icon: "fas fa-analytics", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_AnalyticsTwelves)))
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

                                       .AddItem(new MenuItemDefinition(AppPageNames.Common.ContextOfOrganizations, L("ContextOfOrganization"), icon: "fas fa-building", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ContextOfOrganizations))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.ContextOfOrganizations, L("Dashboard"), url: "App/ContextOfOrganizations", icon: "fas fa-building", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ContextOfOrganizations)))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.ContextOfOrganizationsSetup, L("Setup"), url: "App/ContextOfOrganizations/Setup", icon: "fa fa-wrench")))

                                      .AddItem(new MenuItemDefinition(AppPageNames.Common.Todolists, L("TaskManagement"), url: "App/Todolists", icon: "fas fa-tasks", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Todolists)))

                                      .AddItem(new MenuItemDefinition(AppPageNames.Common.ManagementOfChanges, L("ManagementOfChanges"), icon: "fas fa-repeat", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementOfChanges))
                                    .AddItem(new MenuItemDefinition(AppPageNames.Common.ManagementOfChanges, L("Dashboard"), url: "App/ManagementOfChanges", icon: "fas fa-repeat", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementOfChanges)))
                                 .AddItem(new MenuItemDefinition(AppPageNames.Common.ManagementOfChangesSetup, L("Setup"), url: "App/ManagementOfChanges/Setup", icon: "fa fa-wrench")))

                           //.AddItem(new MenuItemDefinition(AppPageNames.Common.ManagementOfChanges, L("ManagementOfChanges"), url: "App/ManagementOfChanges", icon: "fas fa-repeat", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementOfChanges)))
                           //  .AddItem(new MenuItemDefinition(AppPageNames.Application.Employee, L("EmployeeManagement"), icon: "fas fa-users-cog"))
                           //  .AddItem(new MenuItemDefinition(AppPageNames.Application.Training, L("TrainingManagement"), icon: "fas fa-chalkboard-teacher"))

                           // .AddItem(new MenuItemDefinition(AppPageNames.Common.CorrectiveActions,L("CorrectiveActionsManagement"),url: "App/CorrectiveActions", icon: "fas fa-bug", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_CorrectiveActions)))
                           .AddItem(new MenuItemDefinition(AppPageNames.Common.CorrectiveActions, L("CorrectiveActionsManagement"), url: "App/CorrectiveActions", icon: "fas fa-project-diagram", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_CorrectiveActions)))

                                      // .AddItem(new MenuItemDefinition(AppPageNames.Common.CorrectiveActions, L("Dashboard"), url: "App/CorrectiveActions", icon: "fas fa-project-diagram", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_CorrectiveActions))))
                                      // .AddItem(new MenuItemDefinition(AppPageNames.Common.CorrectiveActionsSetup, L("Setup"), url: "App/CorrectiveActions/Setup", icon: "fa fa-wrench")))

                                      .AddItem(new MenuItemDefinition(AppPageNames.Application.RiskManagement, L("RiskManagement"), icon: "fas fa-bomb", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Risks))
                          //    .AddItem(new MenuItemDefinition(AppPageNames.Common.Consequences,L("Consequences"),url: "App/Consequences",icon: "flaticon-more"))
                          //   .AddItem(new MenuItemDefinition(AppPageNames.Common.Likelihoods,L("Likelihoods"), url: "App/Likelihoods",icon: "flaticon-more"))
                          //  .AddItem(new MenuItemDefinition(AppPageNames.Common.LegendKeys,L("LegendKeys"),url: "App/LegendKeys",icon: "flaticon-more"))
                          //       .AddItem(new MenuItemDefinition(AppPageNames.Common.RiskMatrix, L("RiskMatrix"), url: "App/Risks/RiskMatrix", icon: "fas fa-wrench"))

                          //  .AddItem(new MenuItemDefinition(AppPageNames.Common.RiskTypes,L("RiskTypes"),url: "App/RiskTypes",icon: "fas fa-wrench"))
                          //  .AddItem(new MenuItemDefinition(AppPageNames.Common.RiskImpacts,L("RiskImpacts"),url: "App/RiskImpacts",icon: "fas fa-wrench"))
                          .AddItem(new MenuItemDefinition(AppPageNames.Common.Risks, L("Dashboard"), url: "App/Risks", icon: "fas fa-bomb", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Risks)))
                          // .AddItem(new MenuItemDefinition(AppPageNames.Common.RiskMatrixes, L("RiskMatrix"), url: "App/RiskMatrixes", icon: "fas fa-grip-horizontal"))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.RisksSetup, L("Setup"), url: "App/Risks/Setup", icon: "fa fa-wrench")))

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

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.Objectives, L("ObjectiveAndKeyResults"), icon: "fas fa-bullseye-arrow", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Objectives))
                           //    .AddItem(new MenuItemDefinition(AppPageNames.Application.KeyResult, L("KeyResults"), url: "App/Objectives/KeyResults", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ObjectiveLevels)))
                           //   .AddItem(new MenuItemDefinition(AppPageNames.Common.ObjectiveLevels, L("ObjectiveLevels"), url: "App/ObjectiveLevels", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ObjectiveLevels)))
                           //                       .AddItem(new MenuItemDefinition(AppPageNames.Common.ObjectiveHints, L("ObjectiveHints"), url: "App/ObjectiveHints", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ObjectiveHints)))
                           .AddItem(new MenuItemDefinition(AppPageNames.Common.Objectives, L("Dashboard"), url: "App/Objectives", icon: "fas fa-bullseye-arrow", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Objectives)))
                            .AddItem(new MenuItemDefinition(AppPageNames.Common.ObjectiveSetup, L("Setup"), url: "App/Objectives/Setup", icon: "fa fa-wrench")))
                         
                          .AddItem(new MenuItemDefinition(AppPageNames.Common.KPIs, L("KPIManagement"), url: "App/KPIs", icon: "fas fa-tachometer-alt-fast", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_KPIs))
	                     .AddItem(new MenuItemDefinition(AppPageNames.Common.KPIs, L("Dashboard"), url: "App/KPIs", icon: "fas fa-tachometer-alt-fast", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_KPIs)))
						 .AddItem(new MenuItemDefinition(AppPageNames.Common.KPISetup, L("Setup"), url: "App/KPIs/Setup", icon: "fa fa-wrench")))

						 .AddItem(new MenuItemDefinition(AppPageNames.Common.Projects, L("Projects"), icon: "fas fa-chart-network", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Projects))

                           .AddItem(new MenuItemDefinition(AppPageNames.Common.Projects, L("Dashboard"), url: "App/Projects", icon: "fas fa-chart-network", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Projects)))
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

                          .AddItem(new MenuItemDefinition(AppPageNames.Application.DocumentedInformation, L("DocumentedInformation"), icon: "fas fa-books", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentManagements))
                          //     .AddItem(new MenuItemDefinition(AppPageNames.Common.DocumentCategories, L("DocumentCategories"), url: "App/DocumentCategories", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentCategories)))
                          //    .AddItem(new MenuItemDefinition(AppPageNames.Common.MediaTypes, L("MediaTypes"), url: "App/MediaTypes", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_MediaTypes)))
                          //    .AddItem(new MenuItemDefinition(AppPageNames.Common.DocumentTypes, L("DocumentTypes"), url: "App/DocumentTypes", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentTypes)))
                          .AddItem(new MenuItemDefinition(AppPageNames.Application.Documents, L("Dashboard"), url: "App/DocumentManagements", icon: "fas fa-books", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentManagements)))
                          .AddItem(new MenuItemDefinition(AppPageNames.Common.DocumentManagementsSetup, L("Setup"), url: "App/DocumentManagements/Setup", icon: "fa fa-wrench")))

                           .AddItem(new MenuItemDefinition(AppPageNames.Common.FormBuilders, L("FormBuilder"), icon: "fas fa-cabinet-filing", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_FormBuilders))
                          //     .AddItem(new MenuItemDefinition(AppPageNames.Common.DocumentCategories, L("DocumentCategories"), url: "App/DocumentCategories", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentCategories)))
                          //    .AddItem(new MenuItemDefinition(AppPageNames.Common.MediaTypes, L("MediaTypes"), url: "App/MediaTypes", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_MediaTypes)))
                          //    .AddItem(new MenuItemDefinition(AppPageNames.Common.DocumentTypes, L("DocumentTypes"), url: "App/DocumentTypes", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DocumentTypes)))
                          .AddItem(new MenuItemDefinition(AppPageNames.Common.FormBuilders, L("Dashboard"), url: "App/FormBuilders", icon: "fas fa-cabinet-filing", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_FormBuilders)))
                          .AddItem(new MenuItemDefinition(AppPageNames.Common.FormBuildersSetup, L("Setup"), url: "App/FormBuilders/Setup", icon: "fa fa-wrench")))

                                   //   .AddItem(new MenuItemDefinition(AppPageNames.Application.ExternalDocuments, L("ExternalDocuments"), url: "App/DocumentManagements", icon: "fas fa-bomb", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DisposalMethods)))
                                   //   .AddItem(new MenuItemDefinition(AppPageNames.Application.Manuals, L("Manuals"), url: "App/DocumentManagements", icon: "fas fa-bomb", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_DisposalMethods))))

                                   //  .AddItem(new MenuItemDefinition(AppPageNames.Common.IncidentEstimators, L("IncidentCostEstimator"), icon: "fas fa-calculator")
                                   //  .AddItem(new MenuItemDefinition(AppPageNames.Common.IncidentEstimators, L("Dashboard"), url: "App/IncidentEstimators", icon: "fas fa-calculator-alt", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentEstimators)))
                                   //.AddItem(new MenuItemDefinition(AppPageNames.Common.IncidentCosts, L("Setup"),url: "App/IncidentEstimators/Setup", icon: "fa fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_IncidentCosts))))

                                   .AddItem(new MenuItemDefinition(AppPageNames.Common.Incidents, L("IncidentManagement"), icon: "fas fa-exclamation-circle")
                                   .AddItem(new MenuItemDefinition(AppPageNames.Common.Incidents, L("Dashboard"), url: "App/Incidents", icon: "fas fa-exclamation", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Incidents)))
                                 .AddItem(new MenuItemDefinition(AppPageNames.Common.IncidentsSetup, L("Setup"), url: "App/Incidents/Setup", icon: "fa fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Incidents))))

                         .AddItem(new MenuItemDefinition(AppPageNames.Application.InternalAudit, L("AuditManagement"), icon: "fas fa-clipboard-check", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditSchedules))

                         //       .AddItem(new MenuItemDefinition(AppPageNames.Common.LTAuditCriterias, L("LTAuditCriterias"), url: "App/LTAuditCriterias", icon: "fas fa-wrench", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_Administration_TblQMSAuditCriterias)))
                         //       .AddItem(new MenuItemDefinition(AppPageNames.Common.ChecklistDetails, L("ChecklistMasters"), url: "App/ChecklistDetails", icon: "fas fa-list", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ChecklistDetails)))
                         .AddItem(new MenuItemDefinition(AppPageNames.Common.InternalAuditSchedules, L("Dashboard"), url: "App/InternalAuditSchedules", icon: "fas fa-calendar", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditSchedules)))
                       .AddItem(new MenuItemDefinition(AppPageNames.Application.AuditSetup, L("Setup"), url: "App/InternalAuditSchedules/Setup", icon: "fa fa-wrench")))

                          //   .AddItem(new MenuItemDefinition(AppPageNames.Common.InternalAuditPlans, L("InternalAuditPlans"), url: "App/InternalAuditPlans", icon: "flaticon-more", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditPlans))))
                          //.AddItem(new MenuItemDefinition(AppPageNames.Application.InternalAuditChecklistMaster, L("InternalAuditChecklistMaster"), url: "App/ContextOfOrganization", icon: "fas fa-bomb", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_InternalAuditPlans))))

                          .AddItem(new MenuItemDefinition(AppPageNames.Application.MRM, L("Meetings"), icon: "fas fa-users", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementReviews))

                          .AddItem(new MenuItemDefinition(AppPageNames.Common.ManagementReviews, L("Dashboard"), url: "App/ManagementReviews", icon: "fas fa-users", permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_ManagementReviews)))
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