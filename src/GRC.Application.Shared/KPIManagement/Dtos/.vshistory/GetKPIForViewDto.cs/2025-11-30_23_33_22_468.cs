using System;
using System.Collections.Generic;

namespace GRC.KPIManagement.Dtos
{
    public class GetKPIForViewDto
    {
        public KPIDto KPI { get; set; }
        public List<KPIDto> KPIList { get; set; }

        public List<KPIEntryDto> KPIEntries { get; set; }

        public List<KPIEntryDto> ChartData { get; set; }

        public string OrganizationUnitDisplayName { get; set; }
        public int? FinancialYearMonth { get; set; }
        public int? StartDayOfWeek { get; set; }

        public string CategoryName { get; set; }
		public List<KPIOrganizationUnitLookupTableDto> KPICategoryList { get; set; }
        public decimal? CurrentValue { get; set; }
        public decimal? PreviousValue { get; set; }
        public decimal? TargetValue { get; set; }
        public decimal? ProgressPercentage { get; set; }
        public decimal? TrendPercentage { get; set; }
        public string TrendDirection { get; set; } // "up", "down", "stable"
        public string RAGStatus { get; set; }
        public string FullName { get; set; }
        public List<SparklineDataDto> SparklineData { get; set; }
      
     
        public decimal? Achievement { get; set; }
        public string FormattedAchievement { get; set; }
        public string AchievementLabel { get; set; }
        public string PerformanceStatus { get; set; }
        public string TrendArrow { get; set; }
        public bool IsPositiveTrend { get; set; }
        public List<string> ChartLabels { get; set; }
        public List<decimal> ChartValues { get; set; }
        public List<decimal> TargetValues { get; set; }
    }

    //public class SparklineDataDto
    //{
    //    public DateTime Date { get; set; }
    //    public decimal Value { get; set; }
    //    public string FormattedDate { get; set; }
    //}

}
