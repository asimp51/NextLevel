using GRC.OrganizationContext.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ExternalIssueNegativeImpacts
{
    public class CreateOrEditExternalIssueNegativeImpactModalViewModel
    {
       public CreateOrEditExternalIssueNegativeImpactDto ExternalIssueNegativeImpact { get; set; }

	   
       
	   public bool IsEditMode => ExternalIssueNegativeImpact.Id.HasValue;
    }
}