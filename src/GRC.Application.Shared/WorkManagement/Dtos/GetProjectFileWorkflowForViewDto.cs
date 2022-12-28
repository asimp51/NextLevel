namespace GRC.WorkManagement.Dtos
{
    public class GetProjectFileWorkflowForViewDto
    {
		public ProjectFileWorkflowDto ProjectFileWorkflow { get; set; }

		public string UserName { get; set;}

		public string ProjectFileFileName { get; set;}

        public ProjectFileDto ProjectFile { get; set; }

    }
}