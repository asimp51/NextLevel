using DevExpress.DataAccess.ObjectBinding;
using GRC.CAR.Dtos;
using GRC.Inspection.Dtos;
using GRC.Sessions.Dto;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("CorrectiveActions")]
    [HighlightedClass]
    public class CorrectiveActionsDataSource
    {
        public CreateOrEditCorrectiveActionDto CorrectiveAction { get; set; }

        public string NCSourceName { get; set; }
        public string AuditFinding { get; set; }
        public List<IncidentFileDto> MyFiles { get; set; } = new List<IncidentFileDto>();

        public string InternalAuditScheduleAuditPurpose { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string DocumentManagementDocumentName { get; set; }

        public string OrganizationUnitDisplayName2 { get; set; }

        public string UserName { get; set; }

        public string OrganizationUnitDisplayName3 { get; set; }

        public string UserName2 { get; set; }

        public string UserName3 { get; set; }

        public string UserName4 { get; set; }

        public string UserName5 { get; set; }

        public string UserName6 { get; set; }

        public string UserName7 { get; set; }

        public string UserName8 { get; set; }

        public string UserName9 { get; set; }

        public string UserName10 { get; set; }

        public string UserName11 { get; set; }

        public string UserName12 { get; set; }

        public string UserName13 { get; set; }

        public string UserName14 { get; set; }

        public string OrganizationUnitDisplayName4 { get; set; }
        public string UserName15TakekBy { get; set; }
        public string UserName16ActionVerificationUsers { get; set; }

        public string UserName17changesCommunicatedUsers { get; set; }
        public string UserName18rcaUsers { get; set; }
        public string UserName19 { get; set; }
        public string UserName20rvUsers { get; set; }
        public string UserName21catakenByIdsUsers { get; set; }
        public string UserName22caImpUsers { get; set; }
        public Dictionary<string, string> check { get; set; } = new Dictionary<string, string>(); // Key-Value storage

        public int?  TestLogo{ get; set; }
        public string FileName1 { get; set; }
        public string FileName2 { get; set; }
        public string FileName3 { get; set; }
        public string FileName4 { get; set; }
        public string FileName5 { get; set; }
        public string FileName6 { get; set; }
        public long? TenantId { get; set; }
        public long? UserId { get; set; }
    }
}
