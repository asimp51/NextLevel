using System.Collections.Generic;
using System.Linq;
using Abp.MultiTenancy;
using GRC.Authorization;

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

            var dailySales = new WidgetDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.DailySales,
                "WidgetDailySales",
                side: MultiTenancySides.Tenant,
                usedWidgetFilters: new List<string> { dateRangeFilter.Id },
                permissions: tenantWidgetsDefaultPermission
            );

            var generalStats = new WidgetDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.GeneralStats,
                "WidgetGeneralStats",
                side: MultiTenancySides.Tenant,
                permissions: tenantWidgetsDefaultPermission.Concat(new List<string>{ AppPermissions.Pages_Administration_AuditLogs }).ToList());

            var profitShare = new WidgetDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.ProfitShare,
                "WidgetProfitShare",
                side: MultiTenancySides.Tenant,
                permissions: tenantWidgetsDefaultPermission);

            var memberActivity = new WidgetDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.MemberActivity,
                "WidgetMemberActivity",
                side: MultiTenancySides.Tenant,
                permissions: tenantWidgetsDefaultPermission);

            var regionalStats = new WidgetDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.RegionalStats,
                "WidgetRegionalStats",
                side: MultiTenancySides.Tenant,
                permissions: tenantWidgetsDefaultPermission);

            var salesSummary = new WidgetDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.SalesSummary,
                "WidgetSalesSummary",
                usedWidgetFilters: new List<string>() { dateRangeFilter.Id },
                side: MultiTenancySides.Tenant,
                permissions: tenantWidgetsDefaultPermission);

            var topStats = new WidgetDefinition(
                GRCDashboardCustomizationConsts.Widgets.Tenant.TopStats,
                "WidgetTopStats",
                side: MultiTenancySides.Tenant,
                permissions: tenantWidgetsDefaultPermission);

            //var helloWorld = new WidgetDefinition(
            //                 id: GRCDashboardCustomizationConsts.Widgets.Tenant.HelloWorld,
            //                 name: "WidgetRecentTenants",//localized string key
            //                 side: MultiTenancySides.Tenant,
            //                 usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
            //                 permissions: tenantWidgetsDefaultPermission);

            var AuditByDepartmentChart = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.AuditByDepartmentChart,
                             name: "AuditByDepartmentChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            var AuditChartYTD = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.AuditChartYTD,
                             name: "AuditChartYTD",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            var AuditCount = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.AuditCount,
                             name: "AuditCount",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            //var AuditCountbyStatus = new WidgetDefinition(
            //                 id: GRCDashboardCustomizationConsts.Widgets.Tenant.AuditCountbyStatus,
            //                 name: "AuditCountbyStatus",//localized string key
            //                 side: MultiTenancySides.Tenant,
            //                 usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
            //                 permissions: tenantWidgetsDefaultPermission);

            var ByAuditFindingClassificationChart = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.ByAuditFindingClassificationChart,
                             name: "ByAuditFindingClassificationChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);


            var ByCARCategoryChart = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARCategoryChart,
                             name: "ByCARCategoryChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            var ByCARCountBySource = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARCountBySource,
                             name: "ByCARCountBySource",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            var ByCARCountByStatus = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARCountByStatus,
                             name: "ByCARCountByStatus",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            var ByCARSourceChart = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.ByCARSourceChart,
                             name: "ByCARSourceChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            var CARByDepartmentChart = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.CARByDepartmentChart,
                             name: "CARByDepartmentChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            var CARCategoryByDepartmentChart = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.CARCategoryByDepartmentChart,
                             name: "CARCategoryByDepartmentChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            var CARStatusByDepartmentChart = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.CARStatusByDepartmentChart,
                             name: "WidgetRecentTenants",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            var DMCategoryByDepartmentChart = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.DMCategoryByDepartmentChart,
                             name: "DMCategoryByDepartmentChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            var DMTypeByDepartmentChart = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.DMTypeByDepartmentChart,
                             name: "DMTypeByDepartmentChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            var MRMByDepartmentChart = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.MRMByDepartmentChart,
                             name: "MRMByDepartmentChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);

            var MRMByMeetingTypeChart = new WidgetDefinition(
                             id: GRCDashboardCustomizationConsts.Widgets.Tenant.MRMByMeetingTypeChart,
                             name: "MRMByMeetingTypeChart",//localized string key
                             side: MultiTenancySides.Tenant,
                             usedWidgetFilters: new List<string>() { helloWorldFilter.Id },// you can use any filter you need
                             permissions: tenantWidgetsDefaultPermission);



            //  helloWorld.Permissions.Add(AppPermissions.HelloWorldPermission);

            WidgetDefinitions.Add(generalStats);
            WidgetDefinitions.Add(dailySales);
            WidgetDefinitions.Add(profitShare);
            WidgetDefinitions.Add(memberActivity);
            WidgetDefinitions.Add(regionalStats);
            WidgetDefinitions.Add(topStats);
            WidgetDefinitions.Add(salesSummary);
            ////  WidgetDefinitions.Add(helloWorld);

            //  // Add your tenant side widgets here
            //  WidgetDefinitions.Add(AuditByDepartmentChart);
            //  WidgetDefinitions.Add(AuditChartYTD);
            //  WidgetDefinitions.Add(AuditCount);
            //  WidgetDefinitions.Add(ByAuditFindingClassificationChart);
            //  WidgetDefinitions.Add(ByCARCategoryChart);
            //  WidgetDefinitions.Add(ByCARCountBySource);
            //  WidgetDefinitions.Add(ByCARCountByStatus);
            //  WidgetDefinitions.Add(ByCARSourceChart);
            //  WidgetDefinitions.Add(CARByDepartmentChart);
            //  WidgetDefinitions.Add(CARCategoryByDepartmentChart);
            //  WidgetDefinitions.Add(CARStatusByDepartmentChart);
            //  WidgetDefinitions.Add(DMCategoryByDepartmentChart);
            //  WidgetDefinitions.Add(DMTypeByDepartmentChart);
            //  WidgetDefinitions.Add(MRMByDepartmentChart);
            //  WidgetDefinitions.Add(MRMByMeetingTypeChart);



            #endregion

            #region HostWidgets

            var hostWidgetsDefaultPermission = new List<string>
            {
                AppPermissions.Pages_Administration_Host_Dashboard
            };

            var incomeStatistics = new WidgetDefinition(
                GRCDashboardCustomizationConsts.Widgets.Host.IncomeStatistics,
                "WidgetIncomeStatistics",
                side: MultiTenancySides.Host,
                permissions: hostWidgetsDefaultPermission);

            var hostTopStats = new WidgetDefinition(
                GRCDashboardCustomizationConsts.Widgets.Host.TopStats,
                "WidgetTopStats",
                side: MultiTenancySides.Host,
                permissions: hostWidgetsDefaultPermission);

            var editionStatistics = new WidgetDefinition(
                GRCDashboardCustomizationConsts.Widgets.Host.EditionStatistics,
                "WidgetEditionStatistics",
                side: MultiTenancySides.Host,
                permissions: hostWidgetsDefaultPermission);

            var subscriptionExpiringTenants = new WidgetDefinition(
                GRCDashboardCustomizationConsts.Widgets.Host.SubscriptionExpiringTenants,
                "WidgetSubscriptionExpiringTenants",
                side: MultiTenancySides.Host,
                permissions: hostWidgetsDefaultPermission);

            var recentTenants = new WidgetDefinition(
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

            #endregion

            #region DashboardDefinitions

            // Create dashboard
            var defaultTenantDashboard = new DashboardDefinition(
                GRCDashboardCustomizationConsts.DashboardNames.DefaultTenantDashboard,
                new List<string>
                {
                    generalStats.Id, 
                    dailySales.Id, 
                    profitShare.Id, 
                    memberActivity.Id, 
                    regionalStats.Id, 
                    topStats.Id, 
                    salesSummary.Id,
                  //  helloWorld.Id,
                    AuditByDepartmentChart.Id,
                    AuditChartYTD.Id,
                    AuditCount.Id,
        ByAuditFindingClassificationChart.Id,
        ByCARCategoryChart.Id,
        ByCARCountBySource.Id,
        ByCARCountByStatus.Id,
        ByCARSourceChart.Id,
        CARByDepartmentChart.Id,
        CARCategoryByDepartmentChart.Id ,
        CARStatusByDepartmentChart.Id  ,
        DMCategoryByDepartmentChart.Id  ,
        DMTypeByDepartmentChart.Id  ,
        MRMByDepartmentChart.Id  ,
        MRMByMeetingTypeChart.Id  ,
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

            #endregion




        }

    }
}
