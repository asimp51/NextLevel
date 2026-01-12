using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    public class AuditTemplateDataDto
    {
        public string AutoCode { get; set; }
        public string AuditTypeName { get; set; }
        public int DepartmentCount { get; set; }
        public List<string> DepartmentNames { get; set; }
        public int CriteriaCount { get; set; }
        public List<string> CriteriaNames { get; set; }
        public string AuditLocation { get; set; }
        public string AuditPurpose { get; set; }
    }
}
