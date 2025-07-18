using System;
using System.Collections.Generic;

namespace GRC.SalesVisitManager.Dto
{
    public class ManagerDashboardDto
    {
        public int TotalVisits { get; set; }
        public int TotalLeads { get; set; }
        public double AverageCompletionRate { get; set; }
        public double AverageSuccessRate { get; set; }
        public List<TeamPerformanceDto> TeamPerformances { get; set; }
        public List<UserPerformanceDto> UserPerformances { get; set; }
        public List<ServiceInterestDto> ServiceInterests { get; set; }
        public List<AreaPerformanceDto> AreaPerformances { get; set; }

        public ManagerDashboardDto()
        {
            TeamPerformances = new List<TeamPerformanceDto>();
            UserPerformances = new List<UserPerformanceDto>();
            ServiceInterests = new List<ServiceInterestDto>();
            AreaPerformances = new List<AreaPerformanceDto>();
        }
    }

    public class TeamPerformanceDto
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public int TotalVisits { get; set; }
        public int CompletedVisits { get; set; }
        public int LeadsGenerated { get; set; }
        public double CompletionRate { get; set; }
        public double SuccessRate { get; set; }
        public int MemberCount { get; set; }
    }

    public class UserPerformanceDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string TeamName { get; set; }
        public int TotalVisits { get; set; }
        public int CompletedVisits { get; set; }
        public int LeadsGenerated { get; set; }
        public double CompletionRate { get; set; }
        public double SuccessRate { get; set; }
    }

    public class AreaPerformanceDto
    {
        public int AreaId { get; set; }
        public string AreaName { get; set; }
        public int TotalVisits { get; set; }
        public int LeadsGenerated { get; set; }
        public double SuccessRate { get; set; }
        public int CompanyCount { get; set; }
    }
}