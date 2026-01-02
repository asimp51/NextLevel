using System;
using System.Collections.Generic;

namespace GRC.RiskManagement.Dtos
{
    public class SaveRiskTypeEscalationBulkInput
    {
        public long OrganizationUnitId { get; set; }

        public List<UpdateRiskTypeEscalationDto> RiskTypes { get; set; }
    }
}
