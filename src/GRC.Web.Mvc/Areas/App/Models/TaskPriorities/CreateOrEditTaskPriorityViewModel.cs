using GRC.MRM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TaskPriorities
{
    public class CreateOrEditTaskPriorityModalViewModel
    {
       public CreateOrEditTaskPriorityDto TaskPriority { get; set; }

	   
       
	   public bool IsEditMode => TaskPriority.Id.HasValue;
    }
}