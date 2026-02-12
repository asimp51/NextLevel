using System.Collections.Generic;


namespace GRC.Web.DashboardCustomization
{
    public class DashboardViewConfiguration
    {
        public Dictionary<string, WidgetViewDefinition> WidgetViewDefinitions { get; } = new Dictionary<string, WidgetViewDefinition>();

        public Dictionary<string, WidgetFilterViewDefinition> WidgetFilterViewDefinitions { get; } = new Dictionary<string, WidgetFilterViewDefinition>();

        public DashboardViewConfiguration()
        {
            var jsAndCssFileRoot = "/Areas/App/Views/CustomizableDashboard/Widgets/";
            var viewFileRoot = "~/Areas/App/Views/Shared/Components/CustomizableDashboard/Widgets/";

            #region FilterViewDefinitions

            WidgetFilterViewDefinitions.Add(GRCDashboardCustomizationConsts.Filters.FilterDateRangePicker,
                new WidgetFilterViewDefinition(
                    GRCDashboardCustomizationConsts.Filters.FilterDateRangePicker,
                    viewFileRoot + "DateRangeFilter.cshtml",
                    jsAndCssFileRoot + "DateRangeFilter/DateRangeFilter.min.js",
                    jsAndCssFileRoot + "DateRangeFilter/DateRangeFilter.min.css")
            );

            //add your filters iew definitions here

            WidgetFilterViewDefinitions.Add(
       GRCDashboardCustomizationConsts.Filters.HelloWorldFilter,
       new WidgetFilterViewDefinition(
           GRCDashboardCustomizationConsts.Filters.HelloWorldFilter,
           viewFileRoot + "FilterHelloWorld.cshtml",
           jsAndCssFileRoot + "FilterHelloWorld/FilterHelloWorld.min.js",
           jsAndCssFileRoot + "FilterHelloWorld/FilterHelloWorld.min.css")
     );
            #endregion

            #region WidgetViewDefinitions

            #region TenantWidgets

            //WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.Tenant.DailySales,
            //    new WidgetViewDefinition(
            //        GRCDashboardCustomizationConsts.Widgets.Tenant.DailySales,
            //        viewFileRoot + "DailySales.cshtml",
            //        jsAndCssFileRoot + "DailySales/DailySales.min.js",
            //        jsAndCssFileRoot + "DailySales/DailySales.min.css"));

            //WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.Tenant.GeneralStats,
            //    new WidgetViewDefinition(
            //        GRCDashboardCustomizationConsts.Widgets.Tenant.GeneralStats,
            //        viewFileRoot + "GeneralStats.cshtml",
            //        jsAndCssFileRoot + "GeneralStats/GeneralStats.min.js",
            //        jsAndCssFileRoot + "GeneralStats/GeneralStats.min.css"));

            //WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.Tenant.ProfitShare,
            //    new WidgetViewDefinition(
            //        GRCDashboardCustomizationConsts.Widgets.Tenant.ProfitShare,
            //        viewFileRoot + "ProfitShare.cshtml",
            //        jsAndCssFileRoot + "ProfitShare/ProfitShare.min.js",
            //        jsAndCssFileRoot + "ProfitShare/ProfitShare.min.css"));
  
            //WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.Tenant.MemberActivity,
            //    new WidgetViewDefinition(
            //        GRCDashboardCustomizationConsts.Widgets.Tenant.MemberActivity,
            //        viewFileRoot + "MemberActivity.cshtml",
            //        jsAndCssFileRoot + "MemberActivity/MemberActivity.min.js",
            //        jsAndCssFileRoot + "MemberActivity/MemberActivity.min.css"));

            //WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.Tenant.RegionalStats,
            //    new WidgetViewDefinition(
            //        GRCDashboardCustomizationConsts.Widgets.Tenant.RegionalStats,
            //        viewFileRoot + "RegionalStats.cshtml",
            //        jsAndCssFileRoot + "RegionalStats/RegionalStats.min.js",
            //        jsAndCssFileRoot + "RegionalStats/RegionalStats.min.css",
            //        12,
            //        10));

            //WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.Tenant.SalesSummary,
            //    new WidgetViewDefinition(
            //        GRCDashboardCustomizationConsts.Widgets.Tenant.SalesSummary,
            //        viewFileRoot + "SalesSummary.cshtml",
            //        jsAndCssFileRoot + "SalesSummary/SalesSummary.min.js",
            //        jsAndCssFileRoot + "SalesSummary/SalesSummary.min.css",
            //        6,
            //        10));

            //WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.Tenant.TopStats,
            //    new WidgetViewDefinition(
            //        GRCDashboardCustomizationConsts.Widgets.Tenant.TopStats,
            //        viewFileRoot + "TopStats.cshtml",
            //        jsAndCssFileRoot + "TopStats/TopStats.min.js",
            //        jsAndCssFileRoot + "TopStats/TopStats.min.css",
            //        12,
            //        10));

            //add your tenant side widget definitions here

            //WidgetViewDefinitions.Add(
            // GRCDashboardCustomizationConsts.Widgets.Tenant.HelloWorld,
            // new WidgetViewDefinition(
            //     GRCDashboardCustomizationConsts.Widgets.Tenant.HelloWorld,
            //     viewFileRoot + "WidgetHelloWorld.cshtml",
            //     jsAndCssFileRoot + "WidgetHelloWorld/WidgetHelloWorld.min.js",
            //     jsAndCssFileRoot + "WidgetHelloWorld/WidgetHelloWorld.min.css",
            //     defaultWidth: 6,
            //     defaultHeight: 4));

            WidgetViewDefinitions.Add(
            GRCDashboardCustomizationConsts.Widgets.Tenant.AuditByDepartmentChart,
            new WidgetViewDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.AuditByDepartmentChart,
                viewFileRoot + "AuditByDepartmentChart.cshtml",
                jsAndCssFileRoot + "AuditByDepartmentChart/AuditByDepartmentChart.min.js",
                jsAndCssFileRoot + "AuditByDepartmentChart/AuditByDepartmentChart.min.css",
                defaultWidth: 6,
                defaultHeight: 14));
            WidgetViewDefinitions.Add(
           GRCDashboardCustomizationConsts.Widgets.Tenant.DataVisualization,
           new WidgetViewDefinition(
               GRCDashboardCustomizationConsts.Widgets.Tenant.DataVisualization,
               viewFileRoot + "DataVisualization.cshtml",
               jsAndCssFileRoot + "DataVisualization/DataVisualization.min.js",
               jsAndCssFileRoot + "DataVisualization/DataVisualization.min.css",
               defaultWidth: 12,
               defaultHeight: 30));

            WidgetViewDefinitions.Add(
            GRCDashboardCustomizationConsts.Widgets.Tenant.AuditChartYTD,
            new WidgetViewDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.AuditChartYTD,
                viewFileRoot + "AuditChartYTD.cshtml",
                jsAndCssFileRoot + "AuditChartYTD/AuditChartYTD.min.js",
                jsAndCssFileRoot + "AuditChartYTD/AuditChartYTD.min.css",
                defaultWidth: 6,
                defaultHeight: 14));

            //WidgetViewDefinitions.Add(
            //GRCDashboardCustomizationConsts.Widgets.Tenant.AuditCount,
            //new WidgetViewDefinition(
            //    GRCDashboardCustomizationConsts.Widgets.Tenant.AuditCount,
            //    viewFileRoot + "AuditCount.cshtml",
            //    jsAndCssFileRoot + "AuditCount/AuditCount.min.js",
            //    jsAndCssFileRoot + "AuditCount/AuditCount.min.css",
            //    defaultWidth: 6,
            //    defaultHeight: 10));

            //WidgetViewDefinitions.Add(
            //GRCDashboardCustomizationConsts.Widgets.Tenant.AuditCountbyStatus,
            //new WidgetViewDefinition(
            //    GRCDashboardCustomizationConsts.Widgets.Tenant.AuditCountbyStatus,
            //    viewFileRoot + "AuditCountbyStatus.cshtml",
            //    jsAndCssFileRoot + "AuditCountbyStatus/AuditCountbyStatus.min.js",
            //    jsAndCssFileRoot + "AuditCountbyStatus/AuditCountbyStatus.min.css",
            //    defaultWidth: 6,
            //    defaultHeight: 4));

            WidgetViewDefinitions.Add(
            GRCDashboardCustomizationConsts.Widgets.Tenant.ByAuditFindingClassification,
            new WidgetViewDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.ByAuditFindingClassification,
                viewFileRoot + "ByAuditFindingClassification.cshtml",
                jsAndCssFileRoot + "ByAuditFindingClassification/ByAuditFindingClassification.min.js",
                jsAndCssFileRoot + "ByAuditFindingClassification/ByAuditFindingClassification.min.css",
                defaultWidth: 6,
                defaultHeight: 14));

            WidgetViewDefinitions.Add(
            GRCDashboardCustomizationConsts.Widgets.Tenant.ByAuditFindingClassificationChart,
            new WidgetViewDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.ByAuditFindingClassificationChart,
                viewFileRoot + "ByAuditFindingClassificationChart.cshtml",
                jsAndCssFileRoot + "ByAuditFindingClassificationChart/ByAuditFindingClassificationChart.min.js",
                jsAndCssFileRoot + "ByAuditFindingClassificationChart/ByAuditFindingClassificationChart.min.css",
                defaultWidth: 6,
                defaultHeight: 14));

            WidgetViewDefinitions.Add(
            GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARCategoryChart,
            new WidgetViewDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARCategoryChart,
                viewFileRoot + "ByCARCategoryChart.cshtml",
                jsAndCssFileRoot + "ByCARCategoryChart/ByCARCategoryChart.min.js",
                jsAndCssFileRoot + "ByCARCategoryChart/ByCARCategoryChart.min.css",
                defaultWidth: 6,
                defaultHeight: 14));

            WidgetViewDefinitions.Add(
            GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARCountBySource,
            new WidgetViewDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARCountBySource,
                viewFileRoot + "ByCARCountBySource.cshtml",
                jsAndCssFileRoot + "ByCARCountBySource/ByCARCountBySource.min.js",
                jsAndCssFileRoot + "ByCARCountBySource/ByCARCountBySource.min.css",
                defaultWidth: 6,
                defaultHeight: 14));

            WidgetViewDefinitions.Add(
            GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARCountByStatus,
            new WidgetViewDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARCountByStatus,
                viewFileRoot + "ByCARCountByStatus.cshtml",
                jsAndCssFileRoot + "ByCARCountByStatus/ByCARCountByStatus.min.js",
                jsAndCssFileRoot + "ByCARCountByStatus/ByCARCountByStatus.min.css",
                defaultWidth: 6,
                defaultHeight: 14));

            //WidgetViewDefinitions.Add(
            //GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARSourceChart,
            //new WidgetViewDefinition(
            //    GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARSourceChart,
            //    viewFileRoot + "ByCARSourceChart.cshtml",
            //    jsAndCssFileRoot + "ByCARSourceChart/ByCARSourceChart.min.js",
            //    jsAndCssFileRoot + "ByCARSourceChart/ByCARSourceChart.min.css",
            //    defaultWidth: 6,
            //    defaultHeight: 10));

            WidgetViewDefinitions.Add(
            GRCDashboardCustomizationConsts.Widgets.Tenant.CARByDepartmentChart,
            new WidgetViewDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.CARByDepartmentChart,
                viewFileRoot + "CARByDepartmentChart.cshtml",
                jsAndCssFileRoot + "CARByDepartmentChart/CARByDepartmentChart.min.js",
                jsAndCssFileRoot + "CARByDepartmentChart/CARByDepartmentChart.min.css",
                defaultWidth: 6,
                defaultHeight: 14));

            WidgetViewDefinitions.Add(
            GRCDashboardCustomizationConsts.Widgets.Tenant.CARCategoryByDepartmentChart,
            new WidgetViewDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.CARCategoryByDepartmentChart,
                viewFileRoot + "CARCategoryByDepartmentChart.cshtml",
                jsAndCssFileRoot + "CARCategoryByDepartmentChart/CARCategoryByDepartmentChart.min.js",
                jsAndCssFileRoot + "CARCategoryByDepartmentChart/CARCategoryByDepartmentChart.min.css",
                defaultWidth: 6,
                defaultHeight: 14));

            WidgetViewDefinitions.Add(
            GRCDashboardCustomizationConsts.Widgets.Tenant.CARStatusByDepartmentChart,
            new WidgetViewDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.CARStatusByDepartmentChart,
                viewFileRoot + "CARStatusByDepartmentChart.cshtml",
                jsAndCssFileRoot + "CARStatusByDepartmentChart/CARStatusByDepartmentChart.min.js",
                jsAndCssFileRoot + "CARStatusByDepartmentChart/CARStatusByDepartmentChart.min.css",
                defaultWidth: 6,
                defaultHeight: 14));

            WidgetViewDefinitions.Add(
            GRCDashboardCustomizationConsts.Widgets.Tenant.DMCategoryByDepartmentChart,
            new WidgetViewDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.DMCategoryByDepartmentChart,
                viewFileRoot + "DMCategoryByDepartmentChart.cshtml",
                jsAndCssFileRoot + "DMCategoryByDepartmentChart/DMCategoryByDepartmentChart.min.js",
                jsAndCssFileRoot + "DMCategoryByDepartmentChart/DMCategoryByDepartmentChart.min.css",
                defaultWidth: 6,
                defaultHeight: 14));

            WidgetViewDefinitions.Add(
            GRCDashboardCustomizationConsts.Widgets.Tenant.DMTypeByDepartmentChart,
            new WidgetViewDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.DMTypeByDepartmentChart,
                viewFileRoot + "DMTypeByDepartmentChart.cshtml",
                jsAndCssFileRoot + "DMTypeByDepartmentChart/DMTypeByDepartmentChart.min.js",
                jsAndCssFileRoot + "DMTypeByDepartmentChart/DMTypeByDepartmentChart.min.css",
                defaultWidth: 6,
                defaultHeight: 14));

            WidgetViewDefinitions.Add(
            GRCDashboardCustomizationConsts.Widgets.Tenant.MRMByDepartmentChart,
            new WidgetViewDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.MRMByDepartmentChart,
                viewFileRoot + "MRMByDepartmentChart.cshtml",
                jsAndCssFileRoot + "MRMByDepartmentChart/MRMByDepartmentChart.min.js",
                jsAndCssFileRoot + "MRMByDepartmentChart/MRMByDepartmentChart.min.css",
                defaultWidth: 6,
                defaultHeight: 14));

               WidgetViewDefinitions.Add(
            GRCDashboardCustomizationConsts.Widgets.Tenant.MRMByMeetingTypeChart,
            new WidgetViewDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.MRMByMeetingTypeChart,
                viewFileRoot + "MRMByMeetingTypeChart.cshtml",
                jsAndCssFileRoot + "MRMByMeetingTypeChart/MRMByMeetingTypeChart.min.js",
                jsAndCssFileRoot + "MRMByMeetingTypeChart/MRMByMeetingTypeChart.min.css",
                defaultWidth: 6,
                defaultHeight: 14));

            WidgetViewDefinitions.Add(
         GRCDashboardCustomizationConsts.Widgets.Tenant.ByDocCategoryCount,
         new WidgetViewDefinition(
             GRCDashboardCustomizationConsts.Widgets.Tenant.ByDocCategoryCount,
             viewFileRoot + "ByDocCategoryCount.cshtml",
             jsAndCssFileRoot + "ByDocCategoryCount/ByDocCategoryCount.min.js",
             jsAndCssFileRoot + "ByDocCategoryCount/ByDocCategoryCount.min.css",
             defaultWidth: 6,
             defaultHeight: 14));

            WidgetViewDefinitions.Add(
         GRCDashboardCustomizationConsts.Widgets.Tenant.ByDocTypeCount,
         new WidgetViewDefinition(
             GRCDashboardCustomizationConsts.Widgets.Tenant.ByDocTypeCount,
             viewFileRoot + "ByDocTypeCount.cshtml",
             jsAndCssFileRoot + "ByDocTypeCount/ByDocTypeCount.min.js",
             jsAndCssFileRoot + "ByDocTypeCount/ByDocTypeCount.min.css",
             defaultWidth: 6,
             defaultHeight: 14));


            #endregion

            #region HostWidgets

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.Host.IncomeStatistics,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.Host.IncomeStatistics,
                    viewFileRoot + "IncomeStatistics.cshtml",
                    jsAndCssFileRoot + "IncomeStatistics/IncomeStatistics.min.js",
                    jsAndCssFileRoot + "IncomeStatistics/IncomeStatistics.min.css"));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.Host.TopStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.Host.TopStats,
                    viewFileRoot + "HostTopStats.cshtml",
                    jsAndCssFileRoot + "HostTopStats/HostTopStats.min.js",
                    jsAndCssFileRoot + "HostTopStats/HostTopStats.min.css"));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.Host.EditionStatistics,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.Host.EditionStatistics,
                    viewFileRoot + "EditionStatistics.cshtml",
                    jsAndCssFileRoot + "EditionStatistics/EditionStatistics.min.js",
                    jsAndCssFileRoot + "EditionStatistics/EditionStatistics.min.css"));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.Host.SubscriptionExpiringTenants,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.Host.SubscriptionExpiringTenants,
                    viewFileRoot + "SubscriptionExpiringTenants.cshtml",
                    jsAndCssFileRoot + "SubscriptionExpiringTenants/SubscriptionExpiringTenants.min.js",
                    jsAndCssFileRoot + "SubscriptionExpiringTenants/SubscriptionExpiringTenants.min.css",
                    6,
                    10));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.Host.RecentTenants,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.Host.RecentTenants,
                    viewFileRoot + "RecentTenants.cshtml",
                    jsAndCssFileRoot + "RecentTenants/RecentTenants.min.js",
                    jsAndCssFileRoot + "RecentTenants/RecentTenants.min.css"));

            //add your host side widgets definitions here
            #endregion


            #region KPIWidgets
        

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.ColumnStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.ColumnStats,
                    null,
                    null,
                    null,
                    6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.LineStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.LineStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.SingleKPIStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.SingleKPIStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.StackedKPIStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.StackedKPIStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.MultipleKPIStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.MultipleKPIStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.SingleColumnKPIStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.SingleColumnKPIStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.TrendStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.TrendStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.RAGColumnStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.RAGColumnStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.PieSingleKPIStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.PieSingleKPIStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.PieMultipleKPIStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.PieMultipleKPIStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.GaugeWithTargetStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.GaugeWithTargetStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.GaugeWithGoalStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.GaugeWithGoalStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.RAGGaugeStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.RAGGaugeStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.KPIPerformanceStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.KPIPerformanceStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.MultipleKPITableStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.MultipleKPITableStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.KPIPivotStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.KPIPivotStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.KPIEntryStats,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.KPIEntryStats,
                    null,
                    null,
                    null,
                      6,
                    14
                    ));

            // Report widgets (dropdown)
            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.TopPerformingKPIs,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.TopPerformingKPIs,
                    null, null, null, 6, 14));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.WorstPerformingKPIs,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.WorstPerformingKPIs,
                    null, null, null, 6, 14));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.KPIList,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.KPIList,
                    null, null, null, 6, 14));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.MultipleKPIsBreakdown,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.MultipleKPIsBreakdown,
                    null, null, null, 6, 14));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.MultipleKPIsPivot,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.MultipleKPIsPivot,
                    null, null, null, 6, 14));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.KPIPerformanceReport,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.KPIPerformanceReport,
                    null, null, null, 6, 14));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.UserKPIs,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.UserKPIs,
                    null, null, null, 6, 14));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.DataEntriesByKPI,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.DataEntriesByKPI,
                    null, null, null, 6, 14));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.DataEntriesByUser,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.DataEntriesByUser,
                    null, null, null, 6, 14));

            WidgetViewDefinitions.Add(GRCDashboardCustomizationConsts.Widgets.KPI.AllDataEntries,
                new WidgetViewDefinition(
                    GRCDashboardCustomizationConsts.Widgets.KPI.AllDataEntries,
                    null, null, null, 6, 14));

            #endregion

            #endregion
        }
    }
}
