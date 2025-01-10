namespace GRC.BCM.Dtos
{
    public class GetBIProcessForViewDto
    {
        public BIProcessDto BIProcess { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string BusinessImpactTitle { get; set; }

    }
}