using System;
using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    /// <summary>
    /// DTO for activity data stored as JSON in InternalAuditPlan.ActivitiesJson
    /// </summary>
    public class ActivityJsonDto
    {
        /// <summary>
        /// Unique identifier for the activity (GUID for new activities before DB save)
        /// </summary>
        public string Guid { get; set; }

        /// <summary>
        /// Database ID (null for new activities, has value for existing)
        /// </summary>
        public int? Id { get; set; }

        /// <summary>
        /// Activity date
        /// </summary>
        public DateTime DayDate { get; set; }

        /// <summary>
        /// Start time in HH:mm format (e.g., "09:00")
        /// </summary>
        public string StartTime { get; set; }

        /// <summary>
        /// End time in HH:mm format (e.g., "10:30")
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// Activity description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Is activity completed (controlled via button in modal)
        /// </summary>
        public bool IsFinished { get; set; }

        /// <summary>
        /// List of auditor user IDs
        /// </summary>
        public List<long> AuditorIds { get; set; } = new List<long>();

        /// <summary>
        /// List of audit team member user IDs
        /// </summary>
        public List<long> AuditTeamIds { get; set; } = new List<long>();

        /// <summary>
        /// List of department/organization unit IDs
        /// </summary>
        public List<long> DepartmentIds { get; set; } = new List<long>();

        /// <summary>
        /// Auditor names for display (populated when loading)
        /// </summary>
        public List<string> AuditorNames { get; set; } = new List<string>();

        /// <summary>
        /// Audit team member names for display (populated when loading)
        /// </summary>
        public List<string> AuditTeamNames { get; set; } = new List<string>();

        /// <summary>
        /// Department names for display (populated when loading)
        /// </summary>
        public List<string> DepartmentNames { get; set; } = new List<string>();
    }

    /// <summary>
    /// Wrapper class for the activities JSON structure
    /// </summary>
    public class ActivitiesJsonWrapper
    {
        public List<ActivityJsonDto> Activities { get; set; } = new List<ActivityJsonDto>();
    }
}
