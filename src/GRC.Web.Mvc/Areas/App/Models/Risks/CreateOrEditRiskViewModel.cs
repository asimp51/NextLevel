using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.OrganizationContext.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.Web.Areas.App.Models.Risks
{
    public class CreateOrEditRiskViewModel
    {
       public CreateOrEditRiskDto Risk { get; set; }

	   		public string OrganizationUnitDisplayName { get; set;}
        public IEnumerable<Employee> RiskOwner { get; set; }


        public IEnumerable<SelectListItem> RiskOrganizationUnitList { get; set;}
        public List<ContextIssueIssueCategoryLookupTableDto> ContextIssueIssueCategoryList { get; set; }
        public string[] Team { get; set; }

        public List<ContextIssueIssueTypeLookupTableDto> ContextIssueIssueTypeList { get; set; }
        public List<RiskHazardRiskTypeLookupTableDto> RiskMatrixList { get; set; }

        public bool IsEditMode => Risk.Id.HasValue;
    }
}