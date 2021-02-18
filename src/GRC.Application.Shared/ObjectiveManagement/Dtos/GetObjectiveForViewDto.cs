namespace GRC.ObjectiveManagement.Dtos
{
    public class GetObjectiveForViewDto
    {
		public ObjectiveDto Objective { get; set; }

		public string ObjectiveLevelLevelName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string UserName { get; set;}

		public string LTMonitoringFrequencyFrequencyName { get; set;}

		public string LTProcessProcessName { get; set;}


    }
}