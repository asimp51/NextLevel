using GRC.MRM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TodoStatuses
{
    public class CreateOrEditTodoStatusModalViewModel
    {
       public CreateOrEditTodoStatusDto TodoStatus { get; set; }

	   
       
	   public bool IsEditMode => TodoStatus.Id.HasValue;
    }
}