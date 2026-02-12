using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using Abp.MultiTenancy;
using GRC.Authorization;
using GRC.Tenants.Dashboard.Dto;

namespace GRC.DashboardCustomization.Definitions
{
    public class DashboardConfiguration
    {
        public List<DashboardDefinition> DashboardDefinitions { get; } = new List<DashboardDefinition>();

        public List<WidgetDefinition> WidgetDefinitions { get; } = new List<WidgetDefinition>();

        public List<WidgetFilterDefinition> WidgetFilterDefinitions { get; } = new List<WidgetFilterDefinition>();

        public DashboardConfiguration()
        {
            #region FilterDefinitions

            // These are global filter which all widgets can use
            var dateRangeFilter = new WidgetFilterDefinition(
                GRCDashboardCustomizationConsts.Filters.FilterDateRangePicker,
                "FilterDateRangePicker"
            );

            WidgetFilterDefinitions.Add(dateRangeFilter);

            // Add your filters here

            var helloWorldFilter = new WidgetFilterDefinition(
            GRCDashboardCustomizationConsts.Filters.HelloWorldFilter, "FilterHelloWorld");

            WidgetFilterDefinitions.Add(helloWorldFilter);
            #endregion

            #region WidgetDefinitions

            // Define Widgets

            #region TenantWidgets

            var tenantWidgetsDefaultPermission = new List<string>
            {
                AppPermissions.Pages_Tenant_Dashboard
            };

            //var dailySales = new WidgetDefinition(
            //    GRCDashboardCustomizationConsts.Widgets.Tenant.DailySales,
            //    "WidgetDailySales",
            //    side: MultiTenancySides.Tenant,
            //    usedWidgetFilters: new List<string> { dateRangeFilter.Id },
            //    permissions: tenantWidgetsDefaultPermission
            //);

            //var generalStats = new WidgetDefinition(
            //    GRCDashboardCustomizationConsts.Widgets.Tenant.GeneralStats,
            //    "WidgetGeneralStats",
            //    side: MultiTenancySides.Tenant,
            //    permissions: tenantWidgetsDefaultPermission.Concat(new List<string>{ AppPermissions.Pages_Administration_AuditLogs }).ToList());

            //var profitShare = new WidgetDefinition(
            //    GRCDashboardCustomizationConsts.Widgets.Tenant.ProfitShare,
            //    "WidgetProfitShare",
            //    side: MultiTenancySides.Tenant,
            //    permissions: tenantWidgetsDefaultPermission);

            //var memberActivity = new WidgetDefinition(
            //    GRCDashboardCustomizationConsts.Widgets.Tenant.MemberActivity,
            //    "WidgetMemberActivity",
            //    side: MultiTenancySides.Tenant,
            //    permissions: tenantWidgetsDefaultPermission);

            //var regionalStats = new WidgetDefinition(
            //    GRCDashboardCustomizationConsts.Widgets.Tenant.RegionalStats,
            //    "WidgetRegionalStats",
            //    side: MultiTenancySides.Tenant,
            //    permissions: tenantWidgetsDefaultPermission);

            //var salesSummary = new WidgetDefinition(
            //    GRCDashboardCustomizationConsts.Widgets.Tenant.SalesSummary,
            //    "WidgetSalesSummary",
            //    usedWidgetFilters: new List<string>() { dateRangeFilter.Id },
            //    side: MultiTenancySides.Tenant,
            //    permissions: tenantWidgetsDefaultPermission);

            //var topStats = new WidgetDefinition(
            //    GRCDashboardCustomizationConsts.Widgets.Tenant.TopStats,
            //    "WidgetTopStats",
            //    side: MultiTenancySides.Tenant,
            //    permissions: tenantWidgetsDefaultPermission);

            //var helloWorld = new WidgetDefinition(
            //                 id: GRCDashboardCustomizationConsts.Widgets.Tenant.HelloWorld,
            //                 name: "WidgetRecentTenants",//localized string key
            //                 side: MultiTenancySides.Tenant,
            //                 usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
            //                 permissions: tenantWidgetsDefaultPermission);

            var AuditByDepartmentChart = new WidgetDefinition(
                             guid:"",
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.AuditByDepartmentChart,
                             name: "AuditByDepartmentChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);
            AuditByDepartmentChart.Permissions.Add(AppPermissions.Pages_InternalAuditSchedules);


            var DataVisualization = new WidgetDefinition(
                           guid:"",
                           id: GRCDashboardCustomizationConsts.Widgets.Tenant.DataVisualization,
                           name: "DataVisualization",//localized string key
                           side: MultiTenancySides.Tenant,
                           usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                           permissions: tenantWidgetsDefaultPermission);
            DataVisualization.Permissions.Add(AppPermissions.Pages_AnalyticsTwelves);


            var AuditChartYTD = new WidgetDefinition(
                             guid: "",

                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.AuditChartYTD,
                             name: "AuditChartYTD",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);
            AuditChartYTD.Permissions.Add(AppPermissions.Pages_InternalAuditSchedules);

            //var AuditCount = new WidgetDefinition(
            //                 id: GRCDashboardCustomizationConsts.Widgets.Tenant.AuditCount,
            //                 name: "AuditCount",//localized string key
            //                 side: MultiTenancySides.Tenant,
            //                 usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
            //                 permissions: tenantWidgetsDefaultPermission);
            //AuditCount.Permissions.Add(AppPermissions.Pages_InternalAuditSchedules);



            //var ByAuditFindingClassificationChart = new WidgetDefinition(
            //                 id: GRCDashboardCustomizationConsts.Widgets.Tenant.ByAuditFindingClassificationChart,
            //                 name: "ByAuditFindingClassificationChart",//localized string key
            //                 side: MultiTenancySides.Tenant,
            //                 usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
            //                 permissions: tenantWidgetsDefaultPermission);
            //ByAuditFindingClassificationChart.Permissions.Add(AppPermissions.Pages_InternalAuditSchedules);


            //var ByCARCategoryChart = new WidgetDefinition(
            //                 id: GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARCategoryChart,
            //                 name: "ByCARCategoryChart",//localized string key
            //                 side: MultiTenancySides.Tenant,
            //                 usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
            //                 permissions: tenantWidgetsDefaultPermission);
            //ByCARCategoryChart.Permissions.Add(AppPermissions.Pages_CorrectiveActions);

            var ByCARCountBySource = new WidgetDefinition(
                             guid: "",
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARCountBySource,
                             name: "ByCARCountBySource",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            ByCARCountBySource.Permissions.Add(AppPermissions.Pages_CorrectiveActions);

            var ByCARCountByStatus = new WidgetDefinition(guid: "",
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARCountByStatus,
                             name: "ByCARCountByStatus",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);
            ByCARCountByStatus.Permissions.Add(AppPermissions.Pages_CorrectiveActions);


            //var ByCARSourceChart = new WidgetDefinition(
            //                 id: GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARSourceChart,
            //                 name: "ByCARSourceChart",//localized string key
            //                 side: MultiTenancySides.Tenant,
            //                 usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
            //                 permissions: tenantWidgetsDefaultPermission);

          //  ByCARSourceChart.Permissions.Add(AppPermissions.Pages_CorrectiveActions);


            var CARByDepartmentChart = new WidgetDefinition(guid: "",
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.CARByDepartmentChart,
                             name: "CARByDepartmentChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            CARByDepartmentChart.Permissions.Add(AppPermissions.Pages_CorrectiveActions);

            var CARIssuanceByMonth = new WidgetDefinition(guid: "",
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.CARByDepartmentChart,
                             name: "CARIssuanceByMonth",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            CARIssuanceByMonth.Permissions.Add(AppPermissions.Pages_CorrectiveActions);


            var CARIssuanceByMonthByDepartment = new WidgetDefinition(guid: "",
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.CARByDepartmentChart,
                             name: "CARIssuanceByMonthByDepartment",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            CARIssuanceByMonthByDepartment.Permissions.Add(AppPermissions.Pages_CorrectiveActions);


            var CARStatusByDepartmentChart = new WidgetDefinition(guid: "",
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.CARByDepartmentChart,
                             name: "CARStatusByDepartmentChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            CARStatusByDepartmentChart.Permissions.Add(AppPermissions.Pages_CorrectiveActions);


            var CARCategoryByDepartmentChart = new WidgetDefinition(guid: "",
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.CARCategoryByDepartmentChart,
                             name: "CARCategoryByDepartmentChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            CARCategoryByDepartmentChart.Permissions.Add(AppPermissions.Pages_CorrectiveActions);


            var ByDocCategoryCount = new WidgetDefinition(guid: "",
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.ByDocCategoryCount,
                             name: "ByDocCategoryCount",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);
            ByDocCategoryCount.Permissions.Add(AppPermissions.Pages_DocumentManagements);



            var ByDocTypeCount = new WidgetDefinition(guid: "",
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.ByDocTypeCount,
                             name: "ByDocTypeCount",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);
            ByDocTypeCount.Permissions.Add(AppPermissions.Pages_DocumentManagements);




            var DMCategoryByDepartmentChart = new WidgetDefinition(guid: "",
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.DMCategoryByDepartmentChart,
                             name: "DMCategoryByDepartmentChart",//locatenantWidgetsDefaultPermissionlized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);


            DMCategoryByDepartmentChart.Permissions.Add(AppPermissions.Pages_DocumentManagements);

            var DMTypeByDepartmentChart = new WidgetDefinition(guid: "",
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.DMTypeByDepartmentChart,
                             name: "DMTypeByDepartmentChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            DMTypeByDepartmentChart.Permissions.Add(AppPermissions.Pages_DocumentManagements);


            var MRMByDepartmentChart = new WidgetDefinition(guid: "",
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.MRMByDepartmentChart,
                             name: "MRMByDepartmentChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            MRMByDepartmentChart.Permissions.Add(AppPermissions.Pages_ManagementReviews);


            var MRMByMeetingTypeChart = new WidgetDefinition(guid: "",
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.MRMByMeetingTypeChart,
                             name: "MRMByMeetingTypeChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            MRMByMeetingTypeChart.Permissions.Add(AppPermissions.Pages_ManagementReviews);




            //  helloWorld.Permissions.Add(AppPermissions.HelloWorldPermission);

            //WidgetDefinitions.Add(generalStats);
            //WidgetDefinitions.Add(dailySales);
            //WidgetDefinitions.Add(profitShare);
            //WidgetDefinitions.Add(memberActivity);
            //WidgetDefinitions.Add(regionalStats);
            //WidgetDefinitions.Add(topStats);
            //WidgetDefinitions.Add(salesSummary);
            ////  WidgetDefinitions.Add(helloWorld);

            //  // Add your tenant side widgets here
            WidgetDefinitions.Add(AuditByDepartmentChart);
            WidgetDefinitions.Add(DataVisualization);

            WidgetDefinitions.Add(AuditChartYTD);
           // WidgetDefinitions.Add(AuditCount);
        //    WidgetDefinitions.Add(ByAuditFindingClassificationChart);
        //    WidgetDefinitions.Add(ByCARCategoryChart);
            WidgetDefinitions.Add(ByCARCountBySource);
            WidgetDefinitions.Add(ByCARCountByStatus);
        //    WidgetDefinitions.Add(ByCARSourceChart);
            WidgetDefinitions.Add(CARByDepartmentChart);
            WidgetDefinitions.Add(CARCategoryByDepartmentChart);
            WidgetDefinitions.Add(CARStatusByDepartmentChart);
            WidgetDefinitions.Add(DMCategoryByDepartmentChart);
            WidgetDefinitions.Add(DMTypeByDepartmentChart);
            WidgetDefinitions.Add(ByDocCategoryCount);
            WidgetDefinitions.Add(ByDocTypeCount);

            WidgetDefinitions.Add(MRMByDepartmentChart);
            WidgetDefinitions.Add(MRMByMeetingTypeChart);



            #endregion

            #region HostWidgets

            var hostWidgetsDefaultPermission = new List<string>
            {
                AppPermissions.Pages_Administration_Host_Dashboard
            };

            var incomeStatistics = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.Host.IncomeStatistics,
                "WidgetIncomeStatistics",
                side: MultiTenancySides.Host,
                permissions: hostWidgetsDefaultPermission);

            var hostTopStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.Host.TopStats,
                "WidgetTopStats",
                side: MultiTenancySides.Host,
                permissions: hostWidgetsDefaultPermission);

            var editionStatistics = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.Host.EditionStatistics,
                "WidgetEditionStatistics",
                side: MultiTenancySides.Host,
                permissions: hostWidgetsDefaultPermission);

            var subscriptionExpiringTenants = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.Host.SubscriptionExpiringTenants,
                "WidgetSubscriptionExpiringTenants",
                side: MultiTenancySides.Host,
                permissions: hostWidgetsDefaultPermission);

            var recentTenants = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.Host.RecentTenants,
                "WidgetRecentTenants",
                side: MultiTenancySides.Host,
                usedWidgetFilters: new List<string>() { dateRangeFilter.Id },
                permissions: hostWidgetsDefaultPermission);

            WidgetDefinitions.Add(incomeStatistics);
            WidgetDefinitions.Add(hostTopStats);
            WidgetDefinitions.Add(editionStatistics);
            WidgetDefinitions.Add(subscriptionExpiringTenants);
            WidgetDefinitions.Add(recentTenants);

            // Add your host side widgets here

            #endregion

            #region KPIWidgets

            var kpiWidgetsDefaultPermission = new List<string>
            {
               AppPermissions.Pages_Administration_KPIs
            };


            var columnStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.ColumnStats,
                "WidgetColumnStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission
            );

            var lineStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.LineStats,
                "WidgetLineStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var singleKPIStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.SingleKPIStats,
                "WidgetSingleKPIStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var stackedKPIStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.StackedKPIStats,
                "WidgetStackedKPIStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var multipleKPIStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.MultipleKPIStats,
                "WidgetMultipleKPIStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var singleColumnKPIStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.SingleColumnKPIStats,
                "WidgetSingleColumnKPIStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var trendStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.TrendStats,
                "WidgetTrendStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var rAGColumnStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.RAGColumnStats,
                "WidgetRAGColumnStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var pieSingleKPIStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.PieSingleKPIStats,
                "WidgetPieSingleKPIStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var pieMultipleKPIStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.PieMultipleKPIStats,
                "WidgetPieMultipleKPIStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var gaugeWithTargetStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.GaugeWithTargetStats,
                "WidgetGaugeWithTargetStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var gaugeWithGoalStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.GaugeWithGoalStats,
                "WidgetGaugeWithGoalStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var rAGGaugeStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.RAGGaugeStats,
                "WidgetRAGGaugeStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var kPIPerformanceStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.KPIPerformanceStats,
                "WidgetKPIPerformanceStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var multipleKPITableStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.MultipleKPITableStats,
                "WidgetMultipleKPITableStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var kPIPivotStats = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.KPIPivotStats,
                "WidgetKPIPivotStats",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);


            var kPIEntryStats = new WidgetDefinition(guid: "",
             GRCDashboardCustomizationConsts.Widgets.KPI.KPIEntryStats,
             "WidgetKPIEntryStats",
             side: MultiTenancySides.Tenant,
             permissions: kpiWidgetsDefaultPermission);

            // Report widgets (dropdown)
            var topPerformingKPIs = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.TopPerformingKPIs,
                "WidgetTopPerformingKPIs",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var worstPerformingKPIs = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.WorstPerformingKPIs,
                "WidgetWorstPerformingKPIs",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var kPIList = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.KPIList,
                "WidgetKPIList",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var multipleKPIsBreakdown = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.MultipleKPIsBreakdown,
                "WidgetMultipleKPIsBreakdown",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var multipleKPIsPivot = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.MultipleKPIsPivot,
                "WidgetMultipleKPIsPivot",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var kPIPerformanceReport = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.KPIPerformanceReport,
                "WidgetKPIPerformanceReport",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var userKPIs = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.UserKPIs,
                "WidgetUserKPIs",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var dataEntriesByKPI = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.DataEntriesByKPI,
                "WidgetDataEntriesByKPI",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var dataEntriesByUser = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.DataEntriesByUser,
                "WidgetDataEntriesByUser",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            var allDataEntries = new WidgetDefinition(guid: "",
                GRCDashboardCustomizationConsts.Widgets.KPI.AllDataEntries,
                "WidgetAllDataEntries",
                side: MultiTenancySides.Tenant,
                permissions: kpiWidgetsDefaultPermission);

            WidgetDefinitions.Add(columnStats);
            WidgetDefinitions.Add(lineStats);
            WidgetDefinitions.Add(singleKPIStats);
            WidgetDefinitions.Add(stackedKPIStats);
            WidgetDefinitions.Add(multipleKPIStats);
            WidgetDefinitions.Add(singleColumnKPIStats);
            WidgetDefinitions.Add(trendStats);
            WidgetDefinitions.Add(rAGColumnStats);
            WidgetDefinitions.Add(pieSingleKPIStats);
            WidgetDefinitions.Add(pieMultipleKPIStats);
            WidgetDefinitions.Add(gaugeWithTargetStats);
            WidgetDefinitions.Add(gaugeWithGoalStats);
            WidgetDefinitions.Add(rAGGaugeStats);
            WidgetDefinitions.Add(kPIPerformanceStats);
            WidgetDefinitions.Add(multipleKPITableStats);
            WidgetDefinitions.Add(kPIPivotStats);
            WidgetDefinitions.Add(kPIEntryStats);

            // Report widgets (dropdown)
            WidgetDefinitions.Add(topPerformingKPIs);
            WidgetDefinitions.Add(worstPerformingKPIs);
            WidgetDefinitions.Add(kPIList);
            WidgetDefinitions.Add(multipleKPIsBreakdown);
            WidgetDefinitions.Add(multipleKPIsPivot);
            WidgetDefinitions.Add(kPIPerformanceReport);
            WidgetDefinitions.Add(userKPIs);
            WidgetDefinitions.Add(dataEntriesByKPI);
            WidgetDefinitions.Add(dataEntriesByUser);
            WidgetDefinitions.Add(allDataEntries);

            // Add your host side widgets here

            #endregion


            #endregion



            #region DashboardDefinitions

            // Create dashboard
            var defaultTenantDashboard = new DashboardDefinition(
                GRCDashboardCustomizationConsts.DashboardNames.DefaultTenantDashboard,
                new List<string>
                {
                    //generalStats.Id,1 
                    //dailySales.Id, 
                    //profitShare.Id, 
                    //memberActivity.Id, 
                    //regionalStats.Id, 
                    //topStats.Id, 
                    //salesSummary.Id,
                  //  helloWorld.Id,
                    AuditByDepartmentChart.Id,
                    DataVisualization.Id,
                    AuditChartYTD.Id,
                   // AuditCount.Id,
       // ByAuditFindingClassificationChart.Id,
       // ByCARCategoryChart.Id,
        ByCARCountBySource.Id,
        ByCARCountByStatus.Id,
      //  ByCARSourceChart.Id,
        CARByDepartmentChart.Id,
        CARCategoryByDepartmentChart.Id ,
        CARStatusByDepartmentChart.Id  ,
        DMCategoryByDepartmentChart.Id  ,
        DMTypeByDepartmentChart.Id  ,
        MRMByDepartmentChart.Id  ,
        MRMByMeetingTypeChart.Id  ,
        ByDocTypeCount.Id,
        ByDocCategoryCount.Id ,
    });

            DashboardDefinitions.Add(defaultTenantDashboard);

            var defaultHostDashboard = new DashboardDefinition(
                GRCDashboardCustomizationConsts.DashboardNames.DefaultHostDashboard,
                new List<string>
                {
                    incomeStatistics.Id,
                    hostTopStats.Id,
                    editionStatistics.Id,
                    subscriptionExpiringTenants.Id,
                    recentTenants.Id,
                });

            DashboardDefinitions.Add(defaultHostDashboard);

            // Add your dashboard definiton here

            var defaultKPIDashboard = new DashboardDefinition(
               GRCDashboardCustomizationConsts.DashboardNames.DefaultKPIDashboard,
               new List<string>
               {
                   columnStats.Id,
                   lineStats.Id,
                   singleKPIStats.Id,
                   stackedKPIStats.Id,
                   multipleKPIStats.Id,
                   singleColumnKPIStats.Id,
                   trendStats.Id,

                   rAGColumnStats.Id,
                   pieSingleKPIStats.Id,
                   pieMultipleKPIStats.Id,
                   gaugeWithGoalStats.Id,
                   gaugeWithTargetStats.Id,
                   rAGGaugeStats.Id,
                   kPIPerformanceStats.Id,

                   multipleKPITableStats.Id,
                   kPIPivotStats.Id,
                   kPIEntryStats.Id,

                   // Report widgets (dropdown)
                   topPerformingKPIs.Id,
                   worstPerformingKPIs.Id,
                   kPIList.Id,
                   multipleKPIsBreakdown.Id,
                   multipleKPIsPivot.Id,
                   kPIPerformanceReport.Id,
                   userKPIs.Id,
                   dataEntriesByKPI.Id,
                   dataEntriesByUser.Id,
                   allDataEntries.Id,

               });

            DashboardDefinitions.Add(defaultKPIDashboard);
            #endregion




        }

    }
}
