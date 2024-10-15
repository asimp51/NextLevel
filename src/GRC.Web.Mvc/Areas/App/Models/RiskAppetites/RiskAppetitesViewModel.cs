using GRC.DocumentControl.Dtos;
using GRC.RiskManagement.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Models.RiskAppetites
{
    public class RiskAppetitesViewModel
    {
        public string FilterText { get; set; }
        public List<RiskTypeDto> RiskTypeList { get; set; }
        public List<DocumentManagementOrganizationUnitLookupTableDto>  OrganizationUnitList { get; set; }
    }
}