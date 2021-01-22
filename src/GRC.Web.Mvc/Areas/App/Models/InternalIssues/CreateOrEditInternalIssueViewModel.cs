using GRC.OrganizationContext.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InternalIssues
{
    public class CreateOrEditInternalIssueViewModel
    {
       public CreateOrEditInternalIssueDto InternalIssue { get; set; }

	   		public string IssueCategoryIssueCategoryName { get; set;}
        public List<ContextImpactDto> ContextImpactList { get; set; }
        public List<ContextIssueDto> ContextIssueList { get; set; }
        public List<InternalIssueIssueCategoryLookupTableDto> InternalIssueIssueCategoryList { get; set;}


	   public bool IsEditMode => InternalIssue.Id.HasValue;
    }
}