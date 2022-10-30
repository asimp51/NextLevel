using GRC.LookUps.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Weekdays
{
    public class CreateOrEditWeekdayViewModel
    {
       public CreateOrEditWeekdayDto Weekday { get; set; }

	   		public string ProjectName { get; set;}


       public List<WeekdayProjectLookupTableDto> WeekdayProjectList { get; set;}


	   public bool IsEditMode => Weekday.Id.HasValue;
    }
}