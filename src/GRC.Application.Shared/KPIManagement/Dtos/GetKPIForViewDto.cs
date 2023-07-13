namespace GRC.KPIManagement.Dtos
{
    public class GetKPIForViewDto
    {
        public KPIDto KPI { get; set; }
        public KPIEntryDto KPIEntry { get; set; }


        public string OrganizationUnitDisplayName { get; set; }
		public string FullName { get; set; }

	}
}