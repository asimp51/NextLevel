using GRC.BCM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BIProcesses
{
    public class CreateOrEditBIProcessModalViewModel
    {
        public CreateOrEditBIProcessDto BIProcess { get; set; }
        public List<CreateOrEditBIProcessDto> BIProcesses { get; set; }

        public string BIDepartmentDepartment { get; set; }
        public int? RiskActivityId { get; set; }


        public string RiskActivityActivity { get; set; }

        public List<BIProcessBIDepartmentLookupTableDto> BIProcessBIDepartmentList { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string BusinessImpactTitle { get; set; }

        public List<BIProcessOrganizationUnitLookupTableDto> BIProcessOrganizationUnitList { get; set; }

        public List<BIProcessBusinessImpactLookupTableDto> BIProcessBusinessImpactList { get; set; }
        public bool IsEditMode => BIProcess.Id.HasValue;
    }
}