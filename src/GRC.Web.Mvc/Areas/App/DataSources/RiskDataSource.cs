using DevExpress.DataAccess.ObjectBinding;
using GRC.MRM.Dtos;
using GRC.MRM;
using System.Collections.Generic;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using GRC.RiskManagement.Dtos;
using GRC.RiskManagement;
using Microsoft.AspNetCore.Http;
using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;
using GRC.Dto;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("Risk")]
    [HighlightedClass]
    public class RiskDataSource
    {
   
            public string Title { get; set; }
            public string AutoCode { get; set; }
            public int? RiskMatrixToolId { get; set; }

            public string Description { get; set; }
            public DateTime? NextRiskDate { get; set; }

            public long? TenantId { get; set; }

            public int? RiskType { get; set; }
            public string RiskTypeName { get; set; }

            public int? RiskScope { get; set; }

            public DateTime? DueDate { get; set; }
            public int? Progress { get; set; }

            public long? ApprovalId { get; set; }

            public long? OrganizationUnitId { get; set; }
            public OrganizationUnitDto OrganizationUnitFk { get; set; }
            public UserEditDto UserFk { get; set; }

            public virtual List<RiskActivityDto> RiskActivities { get; set; }
            public string OrganizationUnitDisplayName { get; set; }
            public string UserName { get; set; }
            public string ToolName { get; set; }
            public virtual List<LegendKeyDto> LegendKeyList { get; set; }
            public virtual List<LikelihoodDto> LikelihoodList { get; set; }
            public virtual List<ConsequenceDto> ConsequencesList { get; set; }
            public List<RiskCountDto> RiskCounts { get; set; }
            public List<MatrixCellDto> MatrixCells { get; set; }
        
    }
}
