using GRC.RiskManagement.Dtos;
using GRC.RiskManagement;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using GRC.InternalAudit;
using DevExpress.DataAccess.ObjectBinding;
using System.ComponentModel;
using GRC.InternalAudit.Dtos;
using GRC.Authorization.Users.Dto;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("Audit")]
    [HighlightedClass]
    public class AuditDataSource
    {
    
            public AuditReportTypeDataViewModel AuditReportTypeData { get; set; }



            public int Type { get; set; }
            public bool IsReport { get; set; }
            public InternalAuditScheduleDto InternalAuditSchedule { get; set; }

            public string AuditCriteria { get; set; }
            public string TenantName { get; set; }
            public string MR { get; set; }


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





        
    }

    public class AuditReportDto
    {
        public List<SubClasueDto> SubClasue { get; set; }
        public string MasterTitle { get; set; }
        public int? Id { get; set; }


    }
}
