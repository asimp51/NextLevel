using GRC.BCM.Dtos;
using GRC.Organizations.Dto;
using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.BusinessImpacts
{
    public class BusinessImpactsViewModel
    {
        public string FilterText { get; set; }
        public int? BusinessImpactId { get; set; }

        public List<CreateOrEditBIDepartmentDto> BIDepartments { get; set; }
        public List<RiskOrganizationUnitLookupTableDto> OrganizationUnits  { get; set; }

        // Properties for Dependency page
        public List<OrganizationUnitDto> DepartmentList { get; set; }
        public List<BIProcessDto> ProcessesList { get; set; }
        public int SelectedDepartmentId { get; set; }
        public string SelectedDepartmentName { get; set; }

    }
}