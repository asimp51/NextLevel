using GRC.OrganizationContext.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ExternalIssuePositiveImpacts
{
    public class CreateOrEditExternalIssuePositiveImpactViewModel
    {
       public CreateOrEditExternalIssuePositiveImpactDto ExternalIssuePositiveImpact { get; set; }

	   
       
	   public bool IsEditMode => ExternalIssuePositiveImpact.Id.HasValue;
    }
}