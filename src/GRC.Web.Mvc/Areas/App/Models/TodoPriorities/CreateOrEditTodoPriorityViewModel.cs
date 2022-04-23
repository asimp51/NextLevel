using GRC.MRM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TodoPriorities
{
    public class CreateOrEditTodoPriorityModalViewModel
    {
       public CreateOrEditTodoPriorityDto TodoPriority { get; set; }

	   
       
	   public bool IsEditMode => TodoPriority.Id.HasValue;
    }
}