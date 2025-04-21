using DevExpress.DataAccess.ObjectBinding;
using GRC.Authorization.Users.Dto;
using GRC.InternalAudit.Dtos;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Sessions.Dto;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("AuditPan")]
    [HighlightedClass]
    public class AuditPlanDataSource
    {
        public InternalAuditScheduleDto InternalAuditSchedule { get; set; }

        public string AuditCriteria { get; set; }
        public string TenantName { get; set; }
        public string MR { get; set; }

        public long? TenantId { get; set; }
        public long? UserId { get; set; }
        public string OrganizationUnit { get; set; }
        public Task<List<string>> AuditCriterias { get; set; }

        public Task<List<string>> OrganizationUnits { get; set; }

        public InternalAuditPlanDto InternalAuditPlan { get; set; }
        public List<UserListDto> Auditor { get; set; }
        public List<UserListDto> AuditTeam { get; set; }
        public Task<dynamic> ComplianceMeter { get; set; }

        public InternalAuditPlanAuditorDto InternalAuditPlanAuditor { get; set; }
        public InternalAuditPlanAuditTeamDto InternalAuditPlanAuditTeam { get; set; }
        public int FindingCount1 { get; set; }
        public int FindingCount2 { get; set; }
        public int FindingCount3 { get; set; }
        public int FindingCount4 { get; set; }
        public IEnumerable<dynamic> Findings { get; set; }
        public InternalAuditPlanChecklistDto InternalAuditPlanChecklist { get; set; }
        public GetCurrentLoginInformationsOutput LoginInformations { get; set; }
        public string ReportLeadAuditor { get; set; }
        public string ReportAuditorTeams { get; set; }
    }
}
