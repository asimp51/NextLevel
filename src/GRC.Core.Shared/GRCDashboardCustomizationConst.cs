namespace GRC
{
    public class GRCDashboardCustomizationConsts
    {
        /// <summary>
        /// Main page name your user will see if they dont change default page's name.
        /// </summary>
        public const string DefaultPageName = "Default Page";

        //Must use underscore instead of dot in widget and filter ids
        //(these data are also used as ids in the input in html pages. Please provide appropriate values.)
        public class Widgets
        {
            public class Tenant
            {
                public const string GeneralStats = "Widgets_Tenant_GeneralStats";
                public const string DailySales = "Widgets_Tenant_DailySales";
                public const string ProfitShare = "Widgets_Tenant_ProfitShare";
                public const string MemberActivity = "Widgets_Tenant_MemberActivity";
                public const string RegionalStats = "Widgets_Tenant_RegionalStats";
                public const string SalesSummary = "Widgets_Tenant_SalesSummary";
                public const string TopStats = "Widgets_Tenant_TopStats";
                public const string HelloWorld = "Widgets_Tenant_HelloWorld";

                // application Widget

                public const string AuditByDepartmentChart = "Widgets_Tenant_AuditByDepartmentChart";
                public const string AuditChartYTD = "Widgets_Tenant_AuditChartYTD";
                public const string DataVisualization = "DataVisualization";

                //  public const string AuditCount = "Widgets_Tenant_AuditCount";
                public const string AuditCountbyStatus = "Widgets_Tenant_AuditCountbyStatus";
                public const string ByAuditFindingClassification = "Widgets_Tenant_ByAuditFindingClassification";
                public const string ByAuditFindingClassificationChart = "Widgets_Tenant_ByAuditFindingClassificationChart";
                public const string ByCARCategoryChart = "Widgets_Tenant_ByCARCategoryChart";
                public const string ByCARCountBySource = "Widgets_Tenant_ByCARCountBySource";
                public const string ByCARCountByStatus = "Widgets_Tenant_ByCARCountByStatus";
              //  public const string ByCARSourceChart = "Widgets_Tenant_ByCARSourceChart";
                public const string CARByDepartmentChart = "Widgets_Tenant_CARByDepartmentChart";
                public const string CARCategoryByDepartmentChart = "Widgets_Tenant_CARCategoryByDepartmentChart";
                public const string CARStatusByDepartmentChart = "Widgets_Tenant_CARStatusByDepartmentChart";
                public const string DMCategoryByDepartmentChart = "Widgets_Tenant_DMCategoryByDepartmentChart";
                public const string DMTypeByDepartmentChart = "Widgets_Tenant_DMTypeByDepartmentChart";
                public const string MRMByDepartmentChart = "Widgets_Tenant_MRMByDepartmentChart";
                public const string MRMByMeetingTypeChart = "Widgets_Tenant_MRMByMeetingTypeChart";
                public const string ByDocCategoryCount = "Widgets_Tenant_ByDocCategoryCount";
                public const string ByDocTypeCount= "Widgets_Tenant_ByDocTypeCount";

                // MOC Widgets
                public const string MOCByStatusChart = "Widgets_Tenant_MOCByStatusChart";
                public const string MOCByDepartmentChart = "Widgets_Tenant_MOCByDepartmentChart";
                public const string MOCByPriorityChart = "Widgets_Tenant_MOCByPriorityChart";
                public const string MOCTrendYTD = "Widgets_Tenant_MOCTrendYTD";

            }

            public class Host
            {
                public const string TopStats = "Widgets_Host_TopStats";
                public const string IncomeStatistics = "Widgets_Host_IncomeStatistics";
                public const string EditionStatistics = "Widgets_Host_EditionStatistics";
                public const string SubscriptionExpiringTenants = "Widgets_Host_SubscriptionExpiringTenants";
                public const string RecentTenants = "Widgets_Host_RecentTenants";
            }

            public class KPI
            {
                public const string ColumnStats = "Widgets_KPI_ColumnStats";
                public const string LineStats = "Widgets_KPI_LineStats";
                public const string SingleKPIStats = "Widgets_KPI_SingleKPIStats";
                public const string StackedKPIStats = "Widgets_KPI_StackedKPIStats";
                public const string MultipleKPIStats = "Widgets_KPI_MultipleKPIStats";
                public const string SingleColumnKPIStats = "Widgets_KPI_SingleColumnKPIStats";
                public const string TrendStats = "Widgets_KPI_TrendStats";
                public const string RAGColumnStats = "Widgets_KPI_RAGColumnStats";
                public const string PieSingleKPIStats = "Widgets_KPI_PieSingleKPIStats";
                public const string PieMultipleKPIStats = "Widgets_KPI_PieMultipleKPIStats";
                public const string GaugeWithTargetStats = "Widgets_KPI_GaugeWithTargetStats";
                public const string GaugeWithGoalStats = "Widgets_KPI_GaugeWithGoalStats";
                public const string RAGGaugeStats = "Widgets_KPI_RAGGaugeStats";
                public const string KPIPerformanceStats = "Widgets_KPI_KPIPerformanceStats";
                public const string MultipleKPITableStats = "Widgets_KPI_MultipleKPITableStats";
                public const string KPIPivotStats = "Widgets_KPI_KPIPivotStats";
                public const string KPIEntryStats = "Widgets_KPI_KPIEntryStats";

                // Report widgets (dropdown)
                public const string TopPerformingKPIs = "Widgets_KPI_TopPerformingKPIs";
                public const string WorstPerformingKPIs = "Widgets_KPI_WorstPerformingKPIs";
                public const string KPIList = "Widgets_KPI_KPIList";
                public const string MultipleKPIsBreakdown = "Widgets_KPI_MultipleKPIsBreakdown";
                public const string MultipleKPIsPivot = "Widgets_KPI_MultipleKPIsPivot";
                public const string KPIPerformanceReport = "Widgets_KPI_KPIPerformanceReport";
                public const string UserKPIs = "Widgets_KPI_UserKPIs";
                public const string DataEntriesByKPI = "Widgets_KPI_DataEntriesByKPI";
                public const string DataEntriesByUser = "Widgets_KPI_DataEntriesByUser";
                public const string AllDataEntries = "Widgets_KPI_AllDataEntries";

            }
        }

        public class Filters
        {
            public const string FilterDateRangePicker = "Filters_DateRangePicker";
            public const string HelloWorldFilter = "Filters_HelloWorld";

        }

        public class DashboardNames
        {
            public const string DefaultTenantDashboard = "TenantDashboard";
            public const string DefaultKPIDashboard = "KPIDashboard";
            public const string NoTenantDashboard = "NoDashboard";

            public const string DefaultHostDashboard = "HostDashboard";
        }

        public class Applications
        {
            public const string Mvc = "Mvc";
            public const string Angular = "Angular";
        }
    }
}
