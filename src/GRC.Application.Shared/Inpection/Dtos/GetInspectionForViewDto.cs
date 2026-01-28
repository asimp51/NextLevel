namespace GRC.Inpection.Dtos
{
    public class GetInspectionForViewDto
    {
        public InspectionDto Inspection { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string InspectionTypeTitle { get; set; }

        public string InspectionLocationTitle { get; set; }

        public string ChecklistName { get; set; }

    }
}