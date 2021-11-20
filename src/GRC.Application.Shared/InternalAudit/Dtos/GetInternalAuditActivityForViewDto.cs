namespace GRC.InternalAudit.Dtos
{
    public class GetInternalAuditActivityForViewDto
    {
		public InternalAuditActivityDto InternalAuditActivity { get; set; }

        public string OrganizationUnit { get; set; }
        public string Auditors { get; set; }

    }
    public class AuditActivityOrganizationUnitLookupTableDto
    {
        public long Id { get; set; }

        public string DisplayName { get; set; }
    }
}