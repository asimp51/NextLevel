using GRC.OrganizationContext.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InternalIssuePositiveImpacts
{
    public class CreateOrEditInternalIssuePositiveImpactModalViewModel
    {
       public CreateOrEditInternalIssuePositiveImpactDto InternalIssuePositiveImpact { get; set; }

	   
       
	   public bool IsEditMode => InternalIssuePositiveImpact.Id.HasValue;
    }
}