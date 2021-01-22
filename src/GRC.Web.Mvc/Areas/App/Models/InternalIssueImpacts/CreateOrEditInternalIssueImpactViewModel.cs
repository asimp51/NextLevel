using GRC.OrganizationContext.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InternalIssueImpacts
{
    public class CreateOrEditInternalIssueImpactModalViewModel
    {
       public CreateOrEditInternalIssueImpactDto InternalIssueImpact { get; set; }

	   
       
	   public bool IsEditMode => InternalIssueImpact.Id.HasValue;
    }
}