using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ObjectiveLevels
{
    public class CreateOrEditObjectiveLevelModalViewModel
    {
       public CreateOrEditObjectiveLevelDto ObjectiveLevel { get; set; }

	   
       
	   public bool IsEditMode => ObjectiveLevel.Id.HasValue;
    }
}