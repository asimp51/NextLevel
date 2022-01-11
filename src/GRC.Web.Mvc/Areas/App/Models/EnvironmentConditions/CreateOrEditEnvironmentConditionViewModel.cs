using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.EnvironmentConditions
{
    public class CreateOrEditEnvironmentConditionModalViewModel
    {
       public CreateOrEditEnvironmentConditionDto EnvironmentCondition { get; set; }

	   
       
	   public bool IsEditMode => EnvironmentCondition.Id.HasValue;
    }
}