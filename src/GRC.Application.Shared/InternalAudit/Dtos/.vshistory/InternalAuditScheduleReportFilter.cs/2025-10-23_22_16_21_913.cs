using GRC.BCM.Dtos;
using GRC.LookUps.Dtos;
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
    }
    public class CheckArbicDto
    {
        public string araDisplayName { get; set; }
        public string araName { get; set; }
        public string araDisplay { get; set; }
    }
}
