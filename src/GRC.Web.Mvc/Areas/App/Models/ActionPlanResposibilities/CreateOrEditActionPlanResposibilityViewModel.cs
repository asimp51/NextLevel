using GRC.ObjectiveManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ActionPlanResposibilities
{
    public class CreateOrEditActionPlanResposibilityModalViewModel
    {
       public CreateOrEditActionPlanResposibilityDto ActionPlanResposibility { get; set; }

	   
       
	   public bool IsEditMode => ActionPlanResposibility.Id.HasValue;
    }
}