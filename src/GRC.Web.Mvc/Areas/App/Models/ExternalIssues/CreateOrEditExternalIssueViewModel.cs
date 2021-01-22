using GRC.OrganizationContext.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ExternalIssues
{
    public class CreateOrEditExternalIssueViewModel
    {
       public CreateOrEditExternalIssueDto ExternalIssue { get; set; }

	   		public string IssueCategoryIssueCategoryName { get; set;}

        public List<ContextImpactDto> ContextImpactList { get; set; }
        public List<ContextIssueDto> ContextIssueList { get; set; }

        public List<ExternalIssueIssueCategoryLookupTableDto> ExternalIssueIssueCategoryList { get; set;}


	   public bool IsEditMode => ExternalIssue.Id.HasValue;
    }
}