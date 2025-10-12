using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    public class AuditReportFilterDataDto
    {
        public List<AuditCriteriaDto> AuditCriteria { get; set; }
        public List<DepartmentDto> Department { get; set; }
    }
}
