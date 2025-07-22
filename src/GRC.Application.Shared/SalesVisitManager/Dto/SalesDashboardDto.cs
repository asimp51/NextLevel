using System;
using System.Collections.Generic;

namespace GRC.SalesVisitManager.Dto
{
    public class SalesDashboardDto
    {
        public int TotalVisits { get; set; }
        public int AverageOutcome { get; set; }
        public int UniqueCompanies { get; set; }
        public int HighInterestCompanies { get; set; }
        public List<VisitOverTimeDto> VisitsOverTime { get; set; }
        public List<OutcomeDistributionDto> OutcomeDistribution { get; set; }
        public List<AreaPerformanceDto> PerformanceByArea { get; set; }
        public List<RecentVisitDto> RecentVisits { get; set; }

        public SalesDashboardDto()
        {
            VisitsOverTime = new List<VisitOverTimeDto>();
            OutcomeDistribution = new List<OutcomeDistributionDto>();
            PerformanceByArea = new List<AreaPerformanceDto>();
            RecentVisits = new List<RecentVisitDto>();
        }
    }

    // Legacy DTOs - keeping for backward compatibility
    public class OutcomeStatDto
    {
        public int Outcome { get; set; }
        public string OutcomeText { get; set; }
        public int Count { get; set; }
        public double Percentage { get; set; }
    }

    public class ServiceInterestDto
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public int Count { get; set; }
        public double Percentage { get; set; }
    }
}