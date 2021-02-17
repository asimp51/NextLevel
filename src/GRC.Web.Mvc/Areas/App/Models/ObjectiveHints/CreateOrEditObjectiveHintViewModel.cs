using GRC.ObjectiveManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ObjectiveHints
{
    public class CreateOrEditObjectiveHintModalViewModel
    {
       public CreateOrEditObjectiveHintDto ObjectiveHint { get; set; }

	   
       
	   public bool IsEditMode => ObjectiveHint.Id.HasValue;
    }
}