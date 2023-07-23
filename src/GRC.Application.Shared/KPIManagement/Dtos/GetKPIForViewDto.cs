using System.Collections.Generic;

namespace GRC.KPIManagement.Dtos
{
    public class GetKPIForViewDto
    {
        public KPIDto KPI { get; set; }
        public List<KPIDto> KPIList { get; set; }

        public List<KPIEntryDto> KPIEntry { get; set; }


        public string OrganizationUnitDisplayName { get; set; }
        public string CategoryName { get; set; }

        public string FullName { get; set; }

	}
}