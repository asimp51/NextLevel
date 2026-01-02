using System;
using System.Collections.Generic;

namespace GRC.RiskManagement.Dtos
{
    public class SaveERGatewayBulkInput
    {
        public long OrganizationUnitId { get; set; }

        public List<CreateOrEditERGatewayDto> ERGateways { get; set; }
    }
}
