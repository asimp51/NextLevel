using GRC.OrganizationContext.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.RiskManagement.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.ContextIssues
{
    public class CreateOrEditContextIssueViewModel
    {
       public CreateOrEditContextIssueDto ContextIssue { get; set; }

	   		public string IssueTypeIssueTypeName { get; set;}
        public List<RiskOrganizationUnitLookupTableDto> ContextOrganizationUnitList { get; set; }

        public string IssueCategoryIssueCategoryName { get; set;}
        public List<ContextIssueDto> ContextIssueList { get; set; }
        public List<ContextImpactDto> ContextImpactList { get; set; }

        public List<ContextIssueIssueCategoryLookupTableDto> ContextIssueIssueCategoryList { get; set; }

        //public List<ContextIssueIssueTypeLookupTableDto> ContextIssueIssueTypeList { get; set;}

        public List<SelectListItem> ContextIssueIssueTypeList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Internal" },
        new SelectListItem { Value = "2", Text = "External" },
      


    };

        public bool IsEditMode => ContextIssue.Id.HasValue;
   
    }
    
}