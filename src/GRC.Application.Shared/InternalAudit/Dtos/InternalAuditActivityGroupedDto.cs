using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditActivityGroupedDto
    {
        public DateTime DayDate { get; set; }
        public List<InternalAuditActivityDto> Activities { get; set; }
    }
}
