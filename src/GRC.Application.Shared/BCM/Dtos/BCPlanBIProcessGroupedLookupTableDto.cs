using System.Collections.Generic;

namespace GRC.BCM.Dtos
{
    public class BCPlanBIProcessGroupedLookupTableDto
    {
        public string DepartmentName { get; set; }
        public List<BCPlanBIProcessLookupTableDto> Processes { get; set; }

        public BCPlanBIProcessGroupedLookupTableDto()
        {
            Processes = new List<BCPlanBIProcessLookupTableDto>();
        }
    }
}