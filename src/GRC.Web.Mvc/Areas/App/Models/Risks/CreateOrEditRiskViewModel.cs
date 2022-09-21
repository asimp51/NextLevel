using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.OrganizationContext.Dtos;

namespace GRC.Web.Areas.App.Models.Risks
{
    public class CreateOrEditRiskViewModel
    {
       public CreateOrEditRiskDto Risk { get; set; }

	   		public string OrganizationUnitDisplayName { get; set;}
        public List<dynamic> RiskOwner { get; set; }


        public List<RiskOrganizationUnitLookupTableDto> RiskOrganizationUnitList { get; set;}
        public List<ContextIssueIssueCategoryLookupTableDto> ContextIssueIssueCategoryList { get; set; }

        public List<ContextIssueIssueTypeLookupTableDto> ContextIssueIssueTypeList { get; set; }
        public List<RiskHazardRiskTypeLookupTableDto> RiskMatrixList { get; set; }

        public bool IsEditMode => Risk.Id.HasValue;
    }
}