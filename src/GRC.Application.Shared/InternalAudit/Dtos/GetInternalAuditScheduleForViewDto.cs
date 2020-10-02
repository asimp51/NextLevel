namespace GRC.InternalAudit.Dtos
{
    public class GetInternalAuditScheduleForViewDto
    {
		public InternalAuditScheduleDto InternalAuditSchedule { get; set; }

        public string AuditCriteria { get; set; }

        public string OrganizationUnit { get; set; }
        public string InternalAuditPlan { get; set; }

    }
}