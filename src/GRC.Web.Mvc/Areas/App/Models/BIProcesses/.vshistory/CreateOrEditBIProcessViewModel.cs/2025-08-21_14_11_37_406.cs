using GRC.BCM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.MRM.Dtos;
using GRC.ObjectiveManagement.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.BIProcesses
{
    public class CreateOrEditBIProcessModalViewModel
    {
        public CreateOrEditBIProcessDto BIProcess { get; set; }
        public List<CreateOrEditBIProcessDto> BIProcesses { get; set; }
        public List<BIProcessDto> Processes { get; set; }

        public CreateOrEditBIGeneralDto BIGeneral { get; set; }
        public IEnumerable<Employee> BIGeneralUserList { get; set; }
        public IEnumerable<SelectListItem> BusinessImpactOrganizationUnitList { get; set; }
        public List<CreateOrEditBCResourceDto> BCResources { get; set; }

        public List<ObjectiveTblTeamLookupTableDto> BIGeneralTeamList { get; set; }

        public string BIDepartmentDepartment { get; set; }
        public int? RiskActivityId { get; set; }

        public List<BIVendorVendorLookupTableDto> BIVendorVendorList { get; set; }

        public string RiskActivityActivity { get; set; }

        public List<BIProcessBIDepartmentLookupTableDto> BIProcessBIDepartmentList { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string BusinessImpactTitle { get; set; }
        public int[] Vendors { get; set; }

        public List<BIProcessOrganizationUnitLookupTableDto> BIProcessOrganizationUnitList { get; set; }

        public List<BIProcessBusinessImpactLookupTableDto> BIProcessBusinessImpactList { get; set; }
        public bool IsEditMode => BIProcess.Id.HasValue;
    }
}