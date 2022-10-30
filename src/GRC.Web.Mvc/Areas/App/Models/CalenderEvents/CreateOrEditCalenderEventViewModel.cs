using GRC.WorkManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.CalenderEvents
{
    public class CreateOrEditCalenderEventModalViewModel
    {
       public CreateOrEditCalenderEventDto CalenderEvent { get; set; }

	   		public string ProjectName { get; set;}


       public List<CalenderEventProjectLookupTableDto> CalenderEventProjectList { get; set;}


	   public bool IsEditMode => CalenderEvent.Id.HasValue;
    }
}