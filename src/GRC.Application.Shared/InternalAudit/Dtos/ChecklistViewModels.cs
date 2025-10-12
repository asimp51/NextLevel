using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    public class MastersDto
    {
        public string MasterName { get; set; }
        public int MasterId { get; set; }
        public List<ClausesDto> Clauses { get; set; }
    }

    public class ClausesDto
    {
        public string ClauseName { get; set; }
        public int ClauseId { get; set; }
        public List<QuesDto> Questions { get; set; }
    }

    public class QuesDto
    {
        public string Question { get; set; }
        public int QId { get; set; }
    }

    public class OrganizationPDto
    {
        public List<ClausesDto> SubClause { get; set; }
        public string ProcssName { get; set; }
        public int ProcessId { get; set; }
        public int PlanchecklistId { get; set; }
    }
}
