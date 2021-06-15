using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Weekdays
{
    public class CreateOrEditWeekdayViewModel
    {
       public CreateOrEditWeekdayDto Weekday { get; set; }

	   
       
	   public bool IsEditMode => Weekday.Id.HasValue;
    }
}