using System;
using System.Collections.Generic;

namespace GRC.SalesVisitManager.Dtos
{
    public class DailyVisitPerformanceDto
    {
        public DateTime Date { get; set; }
        public string UserName { get; set; }
        public string WeekLabel { get; set; }

        // KPI Cards
        public int PlannedVisits { get; set; }
        public int ConductedVisits { get; set; }
        public int OpenTasks { get; set; }
        public decimal EstimatedValueToday { get; set; }
        public string EstimatedValueCurrency { get; set; }
        public int OpportunitiesCount { get; set; }

        // Plan Breakdown (donut)
        public int PlannedCount { get; set; }
        public int UnplannedCount { get; set; }
        public int ConductedCount { get; set; }

        // Interest Level (bar chart)
        public List<InterestLevelBreakdownDto> InterestLevels { get; set; }

        // Estimated Value Top (horizontal bar)
        public List<CompanyValueDto> TopCompanyValues { get; set; }

        // Companies Interested Per Service (bar chart)
        public List<ServiceInterestDto> ServiceInterests { get; set; }

        // Visited Companies list
        public List<DailyVisitedCompanyDto> VisitedCompanies { get; set; }
    }

    public class InterestLevelBreakdownDto
    {
        public string Label { get; set; }
        public int Count { get; set; }
        public int Percentage { get; set; }
    }

    public class CompanyValueDto
    {
        public string CompanyName { get; set; }
        public decimal EstimatedValue { get; set; }
    }

    public class ServiceInterestDto
    {
        public string ServiceName { get; set; }
        public int CompanyCount { get; set; }
    }

    public class DailyVisitedCompanyDto
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public List<string> ServiceBadges { get; set; }
        public int? InterestLevel { get; set; }
        public string InterestIcon { get; set; }
    }
}
