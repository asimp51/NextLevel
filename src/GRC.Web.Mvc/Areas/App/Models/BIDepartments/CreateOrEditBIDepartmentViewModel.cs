using GRC.BCM.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BIDepartments
{
    public class CreateOrEditBIDepartmentModalViewModel
    {
        public CreateOrEditBIDepartmentDto BIDepartment { get; set; }

        public string BusinessImpactTitle { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string UserName { get; set; }

        public string UserName2 { get; set; }

        public List<BIDepartmentBusinessImpactLookupTableDto> BIDepartmentBusinessImpactList { get; set; }

        public List<BIDepartmentOrganizationUnitLookupTableDto> BIDepartmentOrganizationUnitList { get; set; }

        public List<BIDepartmentUserLookupTableDto> BIDepartmentUserList { get; set; }

        public bool IsEditMode => BIDepartment.Id.HasValue;
    }
}