using GRC.QMS.App.InternalAudit.Dtos;

namespace GRC.InternalAudit.Dtos
{
    public class GetInternalAuditScheduleForViewDto
    {
		public InternalAuditScheduleDto InternalAuditSchedule { get; set; }

        public string AuditCriteria { get; set; }

        public string OrganizationUnit { get; set; }
        public InternalAuditPlanDto InternalAuditPlan { get; set; }
        public InternalAuditPlanChecklistDto InternalAuditPlanChecklist { get; set; }

    }
}