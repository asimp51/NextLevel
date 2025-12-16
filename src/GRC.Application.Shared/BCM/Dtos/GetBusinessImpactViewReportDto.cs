using GRC.ObjectiveManagement.Dtos;
using GRC.Organizations.Dto;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.BCM.Dtos
{
    public class GetBusinessImpactViewReportDto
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
