namespace GRC.ObjectiveManagement.Dtos
{
    public class GetKeyResultForViewDto
    {
		public KeyResultDto KeyResult { get; set; }

		public string UserName { get; set;}
        public int TaskCount { get; set; }

        public string ObjectiveDescription { get; set;}


    }
}