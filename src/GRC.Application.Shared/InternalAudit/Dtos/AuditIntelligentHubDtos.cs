using System;
using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    // ==========================================
    // Audit Intelligent Hub - DTOs
    // ==========================================

    /// <summary>
    /// DTO for the audit list displayed in the sidebar
    /// </summary>
    public class AuditHubListItemDto
    {
        public int ScheduleId { get; set; }
        public int? PlanId { get; set; }
        public string AuditName { get; set; }
        public string AuditCode { get; set; }
        public string AuditTypeName { get; set; }
        public int? AuditTypeId { get; set; }
        public string DepartmentNames { get; set; }
        public string StatusName { get; set; }
        public int? Status { get; set; }
        public DateTime Date { get; set; }
        public string LeadAuditor { get; set; }
        public string IconClass { get; set; }
        public int? Progress { get; set; }
    }

    /// <summary>
    /// Input filter for loading audit list in sidebar
    /// </summary>
    public class GetAuditHubListInput
    {
        public int? Year { get; set; }
        public int? Quarter { get; set; }
        public long? DepartmentId { get; set; }
        public int? AuditTypeId { get; set; }
        public string SearchText { get; set; }
    }

    /// <summary>
    /// Selection details shown in sidebar when an audit is selected
    /// </summary>
    public class AuditHubSelectionDto
    {
        public int ScheduleId { get; set; }
        public int? PlanId { get; set; }
        public string AuditName { get; set; }
        public string AuditCode { get; set; }
        public string AuditTypeName { get; set; }
        public string DepartmentNames { get; set; }
        public string StatusName { get; set; }
        public int? Status { get; set; }
        public DateTime Date { get; set; }
        public string TentativeDate { get; set; }
        public string LeadAuditor { get; set; }
        public string AuditPurpose { get; set; }
        public string AuditLocation { get; set; }
        public int? ManDays { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Progress { get; set; }
        public string CriteriaNames { get; set; }
    }

    // ------------------------------------------
    // Hub Action 1: Audit Team
    // ------------------------------------------
    public class AuditHubTeamDto
    {
        public string AuditName { get; set; }
        public string LeadAuditor { get; set; }
        public string AuditDate { get; set; }
        public List<AuditHubTeamMemberDto> TeamMembers { get; set; }
        public int TotalMembers { get; set; }
        public int AuditorCount { get; set; }
        public int TeamCount { get; set; }
    }

    public class AuditHubTeamMemberDto
    {
        public long UserId { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }
    }

    // ------------------------------------------
    // Hub Action 2: Nonconformities
    // ------------------------------------------
    public class AuditHubNonconformitiesDto
    {
        public string AuditName { get; set; }
        public int TotalFindings { get; set; }
        public int MajorCount { get; set; }
        public int MinorCount { get; set; }
        public int OpenCount { get; set; }
        public int InProgressCount { get; set; }
        public int ClosedCount { get; set; }
        public List<AuditHubFindingItemDto> Findings { get; set; }
    }

    public class AuditHubFindingItemDto
    {
        public int Id { get; set; }
        public string FindingCode { get; set; }
        public string Classification { get; set; }
        public int? ClassificationId { get; set; }
        public string NCStatement { get; set; }
        public string Finding { get; set; }
        public string Requirement { get; set; }
        public string StatusName { get; set; }
        public int? Status { get; set; }
        public string Standard { get; set; }
        public string Department { get; set; }
        public string Process { get; set; }
        public string Evidence { get; set; }
        public DateTime CreationTime { get; set; }
    }

    // ------------------------------------------
    // Hub Action 3: OFIs (Opportunities for Improvement)
    // ------------------------------------------
    public class AuditHubOFIsDto
    {
        public string AuditName { get; set; }
        public int TotalOFIs { get; set; }
        public List<AuditHubOFIItemDto> OFIs { get; set; }
    }

    public class AuditHubOFIItemDto
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public string Department { get; set; }
        public string Process { get; set; }
        public string StatusName { get; set; }
        public int? Status { get; set; }
        public DateTime CreationTime { get; set; }
    }

    // ------------------------------------------
    // Hub Action 4: Maturity Matrix
    // ------------------------------------------
    public class AuditHubMaturityDto
    {
        public string AuditName { get; set; }
        public double OverallScore { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredQuestions { get; set; }
        public List<MaturityAreaDto> Areas { get; set; }
    }

    public class MaturityAreaDto
    {
        public string AreaName { get; set; }
        public int TotalQuestions { get; set; }
        public int CompliantCount { get; set; }
        public int NonCompliantCount { get; set; }
        public int NotApplicableCount { get; set; }
        public int NotAuditedCount { get; set; }
        public double CompliancePercent { get; set; }
        public int MaturityLevel { get; set; }
    }

    // ------------------------------------------
    // Hub Action 5: Audit Summary
    // ------------------------------------------
    public class AuditHubSummaryDto
    {
        public string AuditName { get; set; }
        public string AuditPurpose { get; set; }
        public string AuditObjective { get; set; }
        public string AuditSummary { get; set; }
        public string Observation { get; set; }
        public string AuditType { get; set; }
        public string LeadAuditor { get; set; }
        public string DepartmentNames { get; set; }
        public string CriteriaNames { get; set; }
        public DateTime Date { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? ManDays { get; set; }
        public string StatusName { get; set; }
        public int? Progress { get; set; }

        // Finding stats
        public int TotalFindings { get; set; }
        public int MajorFindings { get; set; }
        public int MinorFindings { get; set; }
        public int OpenFindings { get; set; }
        public int ClosedFindings { get; set; }

        // Checklist stats
        public int TotalQuestions { get; set; }
        public int CompliantCount { get; set; }
        public int NonCompliantCount { get; set; }
        public int NotApplicableCount { get; set; }
        public int NotAuditedCount { get; set; }
        public double CompliancePercent { get; set; }
    }

    // ------------------------------------------
    // Hub Action 6: Audit Stats
    // ------------------------------------------
    public class AuditHubStatsDto
    {
        public string AuditName { get; set; }
        public int TotalFindings { get; set; }
        public int MajorFindings { get; set; }
        public int MinorFindings { get; set; }
        public int OpenFindings { get; set; }
        public int ClosedFindings { get; set; }
        public int InProgressFindings { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredQuestions { get; set; }
        public int CompliantCount { get; set; }
        public int NonCompliantCount { get; set; }
        public int NotApplicableCount { get; set; }
        public int NotAuditedCount { get; set; }
        public double CompliancePercent { get; set; }
        public int TotalActivities { get; set; }
        public int CompletedActivities { get; set; }
        public int? ManDays { get; set; }
        public int TeamSize { get; set; }
        public int? Progress { get; set; }
    }

    // ------------------------------------------
    // Hub Action 7: Risk Assessment
    // ------------------------------------------
    public class AuditHubRiskDto
    {
        public string AuditName { get; set; }
        public int TotalFindings { get; set; }
        public int MajorFindings { get; set; }
        public int MinorFindings { get; set; }
        public string OverallRiskLevel { get; set; }
        public List<AuditRiskAreaDto> RiskAreas { get; set; }
    }

    public class AuditRiskAreaDto
    {
        public string AreaName { get; set; }
        public int MajorCount { get; set; }
        public int MinorCount { get; set; }
        public string RiskLevel { get; set; }
    }

    // ------------------------------------------
    // Hub Action 8: Recommendations
    // ------------------------------------------
    public class AuditHubRecommendationsDto
    {
        public string AuditName { get; set; }
        public string AuditSummary { get; set; }
        public string Observation { get; set; }
        public int TotalFindings { get; set; }
        public int OpenFindings { get; set; }
        public List<AuditHubFindingItemDto> OpenFindingsList { get; set; }
    }

    // ------------------------------------------
    // Hub Action 9: Timeline
    // ------------------------------------------
    public class AuditHubTimelineDto
    {
        public string AuditName { get; set; }
        public List<AuditTimelineItemDto> TimelineItems { get; set; }
    }

    public class AuditTimelineItemDto
    {
        public DateTime Date { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Type { get; set; } // "schedule", "plan", "activity", "finding"
        public string IconClass { get; set; }
        public string StatusClass { get; set; }
    }

    // ------------------------------------------
    // Hub Action 10: Compare Audits
    // ------------------------------------------
    public class AuditHubCompareDto
    {
        public List<AuditCompareItemDto> Audits { get; set; }
    }

    public class AuditCompareItemDto
    {
        public int ScheduleId { get; set; }
        public string AuditName { get; set; }
        public DateTime Date { get; set; }
        public string AuditType { get; set; }
        public string StatusName { get; set; }
        public int TotalFindings { get; set; }
        public int MajorFindings { get; set; }
        public int MinorFindings { get; set; }
        public double CompliancePercent { get; set; }
        public int? ManDays { get; set; }
        public int TeamSize { get; set; }
    }

    // ------------------------------------------
    // Hub Filter Dropdown Data
    // ------------------------------------------
    public class AuditHubFilterDataDto
    {
        public List<AuditHubDropdownItem> Years { get; set; }
        public List<AuditHubDropdownItem> Quarters { get; set; }
        public List<AuditHubDepartmentItem> Departments { get; set; }
        public List<AuditHubDropdownItem> AuditTypes { get; set; }
    }

    public class AuditHubDropdownItem
    {
        public string Value { get; set; }
        public string Text { get; set; }
    }

    public class AuditHubDepartmentItem
    {
        public long Id { get; set; }
        public string DisplayName { get; set; }
    }
}
