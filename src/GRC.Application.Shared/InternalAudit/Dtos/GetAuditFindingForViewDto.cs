namespace GRC.InternalAudit.Dtos
{
    public class GetAuditFindingForViewDto
    {
		public AuditFindingDto AuditFinding { get; set; }

		public string ChecklistQuestionQuestion { get; set;}
		public string AuditCriteriaName { get; set; }


		public string OrganizationProcessOrganizationProcessName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}


    }
}