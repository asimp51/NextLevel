using GRC.MRM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.AgendaMinutes
{
    public class CreateOrEditAgendaMinuteViewModel
    {
       public CreateOrEditAgendaMinuteDto AgendaMinute { get; set; }

	   
       
	   public bool IsEditMode => AgendaMinute.Id.HasValue;
    }
}