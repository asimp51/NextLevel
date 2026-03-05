using System;
using System.Collections.Generic;

namespace GRC.SalesVisitManager.Dtos
{
    public class SalesDashboardDto
    {
        public int TotalVisitsThisWeek { get; set; }
        public int CompletedVisitsThisWeek { get; set; }
        public int RemainingVisitsThisWeek { get; set; }
        public int NewLeadsThisWeek { get; set; }
        public List<OutcomeDistributionDto> OutcomeDistribution { get; set; }
        public List<WeeklyPerformanceDto> WeeklyPerformance { get; set; }
        public List<RecentVisitDto> RecentVisits { get; set; }
        public List<AiSuggestionDto> Suggestions { get; set; }
        public List<VisitLocationDto> VisitLocations { get; set; }
        public List<PipelineStatusSummaryDto> PipelineSummary { get; set; }
    }

    public class OutcomeDistributionDto
    {
        public string Label { get; set; }
        public int Count { get; set; }
    }

    public class WeeklyPerformanceDto
    {
        public string DayName { get; set; }
        public int Visits { get; set; }
        public int Target { get; set; }
    }

    public class RecentVisitDto
    {
        public DateTime? VisitDate { get; set; }
        public string CompanyName { get; set; }
        public int? Outcome { get; set; }
    }

    public class AiSuggestionDto
    {
        public string Icon { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
    }

    public class VisitLocationDto
    {
        public string CompanyName { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public int? Outcome { get; set; }
        public DateTime? VisitDate { get; set; }
    }

    public class ManagerDashboardDto
    {
        public int TotalTeamVisits { get; set; }
        public int TeamTargetCompletion { get; set; }
        public int TotalLeads { get; set; }
        public int ActiveSalesReps { get; set; }
        public decimal TotalPipelineRevenue { get; set; }
        public int OverdueCount { get; set; }
        public List<TeamMemberPerformanceDto> Leaderboard { get; set; }
        public List<AreaPerformanceDto> AreaPerformance { get; set; }
        public List<AlertDto> Alerts { get; set; }
        public List<PipelineStatusSummaryDto> PipelineSummary { get; set; }
        public List<OutcomeDistributionDto> OutcomeDistribution { get; set; }
        public List<TeamVisitLocationDto> TeamVisitLocations { get; set; }
        public List<WeekOverWeekTrendDto> WeekOverWeekTrend { get; set; }
        public List<OverdueFollowUpDto> OverdueFollowUps { get; set; }
        public List<RevenuePipelineDto> RevenuePipeline { get; set; }
        public TeamActivityHeatmapDto TeamActivityHeatmap { get; set; }
    }

    public class TeamMemberPerformanceDto
    {
        public long UserId { get; set; }
        public string Name { get; set; }
        public int Visits { get; set; }
        public int Target { get; set; }
        public int CompletionPercent { get; set; }
    }

    public class AreaPerformanceDto
    {
        public string AreaName { get; set; }
        public int Visits { get; set; }
        public int AvgOutcome { get; set; }
    }

    public class AlertDto
    {
        public string Icon { get; set; }
        public string Message { get; set; }
        public string Type { get; set; }
    }

    public class PipelineStatusSummaryDto
    {
        public int Status { get; set; }
        public string Label { get; set; }
        public int Count { get; set; }
        public string Color { get; set; }
        public string Icon { get; set; }
    }

    public class TeamVisitLocationDto
    {
        public string CompanyName { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public int? Outcome { get; set; }
        public DateTime? VisitDate { get; set; }
        public long CreatorUserId { get; set; }
        public string RepName { get; set; }
        public string RepColor { get; set; }
    }

    public class WeekOverWeekTrendDto
    {
        public string DayName { get; set; }
        public int ThisWeek { get; set; }
        public int LastWeek { get; set; }
        public int TwoWeeksAgo { get; set; }
    }

    public class OverdueFollowUpDto
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string AreaName { get; set; }
        public int? InterestLevel { get; set; }
        public DateTime? LastVisitDate { get; set; }
        public int DaysSinceVisit { get; set; }
        public string LastVisitedBy { get; set; }
    }

    public class RevenuePipelineDto
    {
        public int Status { get; set; }
        public string Label { get; set; }
        public string Color { get; set; }
        public string Icon { get; set; }
        public decimal TotalValue { get; set; }
        public int DealCount { get; set; }
    }

    public class TeamActivityHeatmapDto
    {
        public List<string> Days { get; set; }
        public List<HeatmapRepRow> Reps { get; set; }
    }

    public class HeatmapRepRow
    {
        public long UserId { get; set; }
        public string RepName { get; set; }
        public List<int> DayCounts { get; set; }
    }

    public class RepDrillDownDto
    {
        public long UserId { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public int VisitsThisWeek { get; set; }
        public int CompletionPercent { get; set; }
        public int AvgOutcome { get; set; }
        public decimal EstimatedRevenue { get; set; }
        public List<OutcomeDistributionDto> OutcomeDistribution { get; set; }
        public List<RecentVisitDto> RecentVisits { get; set; }
        public List<string> CompaniesCovered { get; set; }
    }
}
