using GRC.OrganizationContext.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InternalIssueNegativeImpacts
{
    public class CreateOrEditInternalIssueNegativeImpactModalViewModel
    {
       public CreateOrEditInternalIssueNegativeImpactDto InternalIssueNegativeImpact { get; set; }

	   
       
	   public bool IsEditMode => InternalIssueNegativeImpact.Id.HasValue;
    }
}