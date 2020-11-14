using GRC.ObjectiveManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Objectives
{
    public class CreateOrEditObjectiveViewModel
    {
       public CreateOrEditObjectiveDto Objective { get; set; }

	   
       
	   public bool IsEditMode => Objective.Id.HasValue;
    }
}