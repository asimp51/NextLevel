using GRC.MRM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TaskStatuses
{
    public class CreateOrEditTaskStatusModalViewModel
    {
       public CreateOrEditTaskStatusDto TaskStatus { get; set; }

	   
       
	   public bool IsEditMode => TaskStatus.Id.HasValue;
    }
}