using GRC.LookUps.Dtos;
using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    /// <summary>
    /// Contains all data needed to render the CreateOrEdit view
    /// </summary>
    public class AuditScheduleViewModelDataDto
    {
        public CreateOrEditInternalAuditScheduleDto InternalAuditSchedule { get; set; }
        public int AuditTypeId { get; set; }
        public List<LTAuditTypeDto> AuditTypes { get; set; }
        public List<DepartmentHierarchyDto> Departments { get; set; }
        public List<AuditCriteriaItemDto> AuditCriteria { get; set; }
        public List<long> SelectedDepartments { get; set; }
        public List<int> SelectedCriteria { get; set; }
    }

    public class DepartmentHierarchyDto
    {
        public string Id { get; set; }
        public string ParentId { get; set; }
        public long DepartmentId { get; set; }
        public string DisplayName { get; set; }
        public bool HasChildren { get; set; }
        public bool Expanded { get; set; }
        public bool Selectable { get; set; }
    }

    public class AuditCriteriaItemDto
    {
        public int Id { get; set; }
        public string DisplayName { get; set; }
        public int AuditTypeId { get; set; }
        public string AuditTypeName { get; set; }
    }
}
