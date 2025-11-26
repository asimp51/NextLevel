using System.Collections.Generic;

namespace GRC.KPIManagement.Dtos
{
    public class GetKPIForViewDto
    {
        public KPIDto KPI { get; set; }
        public List<KPIDto> KPIList { get; set; }

        public List<KPIEntryDto> KPIEntries { get; set; }

        public List<KPIEntryDto> ChartData { get; set; }

        public string OrganizationUnitDisplayName { get; set; }
        public int? FinancialYearMonth { get; set; }
        public int? StartDayOfWeek { get; set; }

        public string CategoryName { get; set; }
		public List<KPIOrganizationUnitLookupTableDto> KPICategoryList { get; set; }

		public string FullName { get; set; }
        public decimal? CurrentValue { get; set; }
        public decimal? ProgressPercentage { get; set; }
        public string RAGStatus { get; set; }

    }
}