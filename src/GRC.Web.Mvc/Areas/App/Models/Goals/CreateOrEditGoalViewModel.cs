using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Goals
{
    public class CreateOrEditGoalViewModel
    {
       public CreateOrEditGoalDto Goal { get; set; }

	   
       
	   public bool IsEditMode => Goal.Id.HasValue;
    }
}