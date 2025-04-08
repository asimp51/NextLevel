using GRC.DocumentControl.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.SkillSets
{
    public class SkillSetsViewModel
    {
        public string FilterText { get; set; }
        public List<DocumentManagementOrganizationUnitLookupTableDto> OrganizationUnits { get; set; }


    }
}