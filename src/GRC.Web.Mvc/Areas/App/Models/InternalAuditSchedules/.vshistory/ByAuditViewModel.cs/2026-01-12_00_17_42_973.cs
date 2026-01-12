using GRC.Authorization.Users;
using GRC.InternalAudit.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.InternalAuditSchedules
{
    /// <summary>
    /// Strongly-typed ViewModel for ByAudit ViewComponent
    /// Eliminates dynamic types and provides compile-time type safety
    /// </summary>
    public class ByAuditViewModel
    {
        // Compliance percentages
        public decimal CompliantPercentage { get; set; }
        public decimal NonCompliantPercentage { get; set; }

        // Chart data (serialized JSON strings for JavaScript)
        public string ChartDataJson { get; set; }
        public string AuditCountFieldJson { get; set; }
        public string AuditCountJson { get; set; }

        // Strongly-typed checklist data
        public ChecklistDataViewModel Checklist { get; set; }

        // Checklist type identifier (1 = Clause-based, 2 = Process-based)
        public int ChecklistType { get; set; }

        // Audit team members
        public List<User> AuditTeam { get; set; } = new List<User>();

        // Audit plan identifiers
        public int AuditPlanId { get; set; }
        public int? InternalAuditPlanChecklistId { get; set; }

        // Display mode
        public bool IsList { get; set; }
        public int Type { get; set; }
    }

    /// <summary>
    /// Strongly-typed wrapper for checklist data
    /// Contains either Clauses (clause-based) OR Departments (process-based)
    /// </summary>
    public class ChecklistDataViewModel
    {
        /// <summary>
        /// For clause-based checklists
        /// </summary>
        public List<MastersDto> Clauses { get; set; } = new List<MastersDto>();

        /// <summary>
        /// For process-based checklists
        /// </summary>
        public List<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();

        /// <summary>
        /// Helper to check if this is a clause-based checklist
        /// </summary>
        public bool IsClauseBased => Clauses != null && Clauses.Count > 0;

        /// <summary>
        /// Helper to check if this is a process-based checklist
        /// </summary>
        public bool IsProcessBased => Departments != null && Departments.Count > 0;
    }
}
