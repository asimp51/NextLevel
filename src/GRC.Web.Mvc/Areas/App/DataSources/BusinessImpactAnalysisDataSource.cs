using DevExpress.DataAccess.ObjectBinding;
using GRC.BCM.Dtos;
using GRC.ObjectiveManagement.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("BusinessImpactAnalysis")]
    [HighlightedClass]
    public class BusinessImpactAnalysisDataSource
    {
        public CreateOrEditBusinessImpactDto BusinessImpact { get; set; }
        public IEnumerable<SelectListItem> BusinessImpactOrganizationUnitList { get; set; }
        public long[] OrganizationUnits { get; set; }
        public int[] Teams { get; set; }

        public List<ObjectiveTblTeamLookupTableDto> BusinessImpactTblTeamList { get; set; }
        public List<TeamDetailDto> BusinessImpactTblTeamMemberList { get; set; }
        public List<BIProcessGroupDto> DepartmentWithBIProcesses { get; set; }
        public DynamicFormRoot DynamicJsonData { get; set; }
        public int? TenantId { get; set; }
        public int? UserId { get; set; }
    }
}
