using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.BCM.Dtos
{
    public class BIProcessGroupDto
    {
        public long? OrganizationUnitId { get; set; }
        public List<CreateOrEditBIProcessDto> Processes { get; set; }
    }
}
