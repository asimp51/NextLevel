using GRC.OrganizationContext.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ContextIssues
{
    public class CreateOrEditContextIssueViewModel
    {
       public CreateOrEditContextIssueDto ContextIssue { get; set; }

	   		public string IssueTypeIssueTypeName { get; set;}

		public string IssueCategoryIssueCategoryName { get; set;}
        public List<ContextIssueDto> ContextIssueList { get; set; }
        public List<ContextImpactDto> ContextImpactList { get; set; }

        public List<ContextIssueIssueCategoryLookupTableDto> ContextIssueIssueCategoryList { get; set; }

        public List<ContextIssueIssueTypeLookupTableDto> ContextIssueIssueTypeList { get; set;}


        public bool IsEditMode => ContextIssue.Id.HasValue;
    }
}