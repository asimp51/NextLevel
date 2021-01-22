using GRC.OrganizationContext.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ExternalIssueImpacts
{
    public class CreateOrEditExternalIssueImpactViewModel
    {
       public CreateOrEditExternalIssueImpactDto ExternalIssueImpact { get; set; }

	   
       
	   public bool IsEditMode => ExternalIssueImpact.Id.HasValue;
    }
}