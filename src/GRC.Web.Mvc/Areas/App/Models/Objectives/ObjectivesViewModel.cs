using GRC.ObjectiveManagement.Dtos;
using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.Objectives
{
    public class ObjectivesViewModel
    {
		public string FilterText { get; set; }
        public List<ObjectiveObjectiveLevelLookupTableDto> ObjectiveLevelList { get; set; }
        public List<GetOrganizationUnitDto> OrganizationUnitList { get; set; }

        
    }
}