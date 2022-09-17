namespace GRC.OrganizationContext.Dtos
{
    public class GetContextIssueForViewDto
    {
		public ContextIssueDto ContextIssue { get; set; }

		public string IssueTypeIssueTypeName { get; set;}

		public string IssueCategoryIssueCategoryName { get; set;}

        public string OrganizationUnitName { get; set; }

    }
}