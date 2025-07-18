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
using GRC.Organizations.Dto;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("ContextOfOrganization")]
    [HighlightedClass]
    public class ContextOfOrganizationDataSource
    {
        public List<RiskOrganizationUnitLookupTableDto> ContextOrganizationUnitList { get; set; }

        public Organizations.Dto.OrganizationUnitDto ContextOfOrganization { get; set; }
        public List<RiskHazardRiskTypeLookupTableDto> SectorsList { get; set; }
        public List<Organizations.Dto.Locations> LocationList { get; set; }
        public List<Organizations.Dto.Standards> StandardList { get; set; }
        public IEnumerable<Employee> ContextUserList { get; set; }

        public List<AnalysisModel> Analyses { get; set; } = new List<AnalysisModel>();
        public List<PestelAnalysisModel> PestelAnalyses { get; set; } = new List<PestelAnalysisModel>();
        public string SectorName { get; set; }
     
        public List<PestelFactorItem> PestelLegal { get; set; }
        public List<SwotPairSWDto> SwotSWPairs { get; set; }
        public List<SwotPairOTDto> SwotOTPairs { get; set; }
        public List<PestelPairPEDto> PestelPairPE { get; set; }
        public List<PestelPairSTDto> PestelPairST { get; set; }
        public List<PestelPairELDto> PestelPairEL { get; set; }
        public virtual string Stakeholders { get; set; }
        public List<RiskOrganizationUnitLookupTableDto> DepartmentWithKeyProcess { get; set; }
    }
}
