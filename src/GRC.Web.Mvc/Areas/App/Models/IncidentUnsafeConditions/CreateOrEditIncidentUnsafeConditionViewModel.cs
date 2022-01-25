using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentUnsafeConditions
{
    public class CreateOrEditIncidentUnsafeConditionModalViewModel
    {
       public CreateOrEditIncidentUnsafeConditionDto IncidentUnsafeCondition { get; set; }

	   
       
	   public bool IsEditMode => IncidentUnsafeCondition.Id.HasValue;
    }
}