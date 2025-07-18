using System;
using System.Collections.Generic;

namespace GRC.SalesVisitManager.Dto
{
    public class SalesDashboardDto
    {
        public int PlannedVisits { get; set; }
        public int CompletedVisits { get; set; }
        public int CompletionPercentage { get; set; }
        public int NewLeads { get; set; }
        public int FollowUps { get; set; }
        public int TotalVisitsThisWeek { get; set; }
        public int TotalVisitsThisMonth { get; set; }
        public double AverageOutcome { get; set; }
        public List<SalesVisitDto> RecentVisits { get; set; }
        public List<SalesCompanyDto> HighInterestCompanies { get; set; }
        public List<OutcomeStatDto> OutcomeStats { get; set; }
        public List<ServiceInterestDto> ServiceInterests { get; set; }

        public SalesDashboardDto()
        {
            RecentVisits = new List<SalesVisitDto>();
            HighInterestCompanies = new List<SalesCompanyDto>();
            OutcomeStats = new List<OutcomeStatDto>();
            ServiceInterests = new List<ServiceInterestDto>();
        }
    }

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