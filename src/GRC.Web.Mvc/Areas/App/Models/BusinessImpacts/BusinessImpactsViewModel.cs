using GRC.BCM.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.BusinessImpacts
{
    public class BusinessImpactsViewModel
    {
        public string FilterText { get; set; }
        public int? BusinessImpactId { get; set; }

        public List<CreateOrEditBIDepartmentDto> BIDepartments { get; set; }
        public List<OrganizationUnitDto> OrganizationUnits  { get; set; }

    }
}