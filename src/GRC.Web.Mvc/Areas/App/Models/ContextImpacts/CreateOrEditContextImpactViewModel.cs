using GRC.OrganizationContext.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ContextImpacts
{
    public class CreateOrEditContextImpactModalViewModel
    {
       public CreateOrEditContextImpactDto ContextImpact { get; set; }

	   
       
	   public bool IsEditMode => ContextImpact.Id.HasValue;
    }
}