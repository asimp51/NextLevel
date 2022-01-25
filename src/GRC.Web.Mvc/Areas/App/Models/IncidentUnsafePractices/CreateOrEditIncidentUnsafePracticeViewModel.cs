using GRC.Inspection.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentUnsafePractices
{
    public class CreateOrEditIncidentUnsafePracticeViewModel
    {
       public CreateOrEditIncidentUnsafePracticeDto IncidentUnsafePractice { get; set; }

	   		public string IncidentIncidentName { get; set;}

		public string IncidentUnsafePeopleName { get; set;}


       public List<IncidentUnsafePracticeIncidentLookupTableDto> IncidentUnsafePracticeIncidentList { get; set;}

public List<IncidentUnsafePracticeIncidentUnsafePeopleLookupTableDto> IncidentUnsafePracticeIncidentUnsafePeopleList { get; set;}


	   public bool IsEditMode => IncidentUnsafePractice.Id.HasValue;
    }
}