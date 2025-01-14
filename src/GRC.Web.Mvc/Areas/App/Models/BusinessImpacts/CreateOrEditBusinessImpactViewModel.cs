using GRC.BCM.Dtos;

using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using GRC.ObjectiveManagement.Dtos;

namespace GRC.Web.Areas.App.Models.BusinessImpacts
{
    public class CreateOrEditBusinessImpactViewModel
    {
        public CreateOrEditBusinessImpactDto BusinessImpact { get; set; }
        public IEnumerable<SelectListItem> BusinessImpactOrganizationUnitList { get; set; }
        public long[] OrganizationUnits { get; set; }
        public int[] Teams { get; set; }

        public List<ObjectiveTblTeamLookupTableDto> BusinessImpactTblTeamList { get; set; }

        public bool IsEditMode => BusinessImpact.Id.HasValue;
    }
}