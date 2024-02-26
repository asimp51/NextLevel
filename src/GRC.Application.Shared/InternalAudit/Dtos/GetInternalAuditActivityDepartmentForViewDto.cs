namespace GRC.InternalAudit.Dtos
{
    public class GetInternalAuditActivityDepartmentForViewDto
    {
        public InternalAuditActivityDepartmentDto InternalAuditActivityDepartment { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string InternalAuditActivityDescription { get; set; }

    }
}