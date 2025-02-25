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
     
            public List<AuditReportDto> AuditReports { get; set; }
            //public List<string> MainClause { get; set; }
            //public List<double?> MainClausePer { get; set; }
            public List<MainClauseData> MainClauseDataList { get; set; }
            public int TotalFindings { get; set; }
            public List<AuditReportViewModel> InternalAuditSchedules { get; set; } // Add this property  
           public List<GetAuditFindingForViewDto> AuditFinding { get; set; }


    }
}
