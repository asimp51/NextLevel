using GRC.MRM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.AgendaTasks
{
    public class CreateOrEditAgendaTaskViewModel
    {
       public CreateOrEditAgendaTaskDto AgendaTask { get; set; }

	   
       
	   public bool IsEditMode => AgendaTask.Id.HasValue;
    }
}