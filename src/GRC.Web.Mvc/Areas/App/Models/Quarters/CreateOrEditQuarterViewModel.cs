using GRC.ObjectiveManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Quarters
{
    public class CreateOrEditQuarterModalViewModel
    {
       public CreateOrEditQuarterDto Quarter { get; set; }

	   
       
	   public bool IsEditMode => Quarter.Id.HasValue;
    }
}