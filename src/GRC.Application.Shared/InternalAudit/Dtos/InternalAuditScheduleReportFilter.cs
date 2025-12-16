using GRC.BCM.Dtos;
using GRC.LookUps.Dtos;
using GRC.RiskManagement.Dtos;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditScheduleReportFilter
    {
        public List<AuditCriteriaDto> AuditCriteria { get; set; }
        public List<DepartmentDto> Department { get; set; }

    }
    public class AuditCriteriaDto
    {
        public int? Id { get; set; }
        public string AuditCriteriaName { get; set; }
       
    }
    public class DepartmentDto
    {
        public long? Id { get; set; }
        public string DisplayName { get; set; }

        [JsonProperty("id")]
        public int? NumericId { get; set; }

        [JsonProperty("departmentId")]
        public int DepartmentId { get; set; }
        [JsonProperty("departmentName")]
        public string DepartmentName { get; set; }
        public List<ClausesDto> SubClause { get; set; }
        public string ProcessName { get; set; }
        public int ProcessId { get; set; }
        public int PlanchecklistId { get; set; }

        [JsonProperty("processes")]
        public List<ProcessDto> Processes { get; set; }
    }

    public class ProcessDto
    {
        [JsonProperty("id")]
        public int? NumericId { get; set; }

        [JsonProperty("processId")]
        public int ProcessId { get; set; }

        [JsonProperty("processName")]
        public string ProcessName { get; set; }

        [JsonProperty("questions")]
        public List<QuesDto> Questions { get; set; }
    }

    public class CheckArbicDto
    {
        public string araDisplayName { get; set; }
        public string araName { get; set; }
        public string araDisplay { get; set; }
    }

    /// <summary>
    /// DTO for process risk count indicator
    /// </summary>
    public class ProcessRiskCountDto
    {
        public int ActivityId { get; set; }
        public string ActivityName { get; set; }
        public int RiskCount { get; set; }
    }

    /// <summary>
    /// DTO for detailed risk information in modal
    /// </summary>
    public class ProcessRiskDetailDto
    {
        public int RiskHazardId { get; set; }
        public string RiskTitle { get; set; }
        public string RiskDescription { get; set; }
        public string RiskLevel { get; set; }
        public int? RiskLevelId { get; set; }
        public string RiskStatus { get; set; }
        public string Mitigation { get; set; }
        public string Owner { get; set; }
        public decimal? Likelihood { get; set; }
        public decimal? Impact { get; set; }
        public decimal? RiskScore { get; set; }
    }

    /// <summary>
    /// Input for getting risks by activity
    /// </summary>
    public class GetRisksByActivityInput
    {
        public int ActivityId { get; set; }
        public string ActivityName { get; set; }
    }

    /// <summary>
    /// Lightweight DTO for checklist data (for communication modal)
    /// </summary>
    public class ChecklistDataForCommunicationDto
    {
        public int Id { get; set; }
        public string JsonData { get; set; }
        public int? Type { get; set; }
    }
}
