using GRC.ObjectiveManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ActionPlans
{
    public class CreateOrEditActionPlanViewModel
    {
       public CreateOrEditActionPlanDto ActionPlan { get; set; }

	   
       
	   public bool IsEditMode => ActionPlan.Id.HasValue;
    }
}