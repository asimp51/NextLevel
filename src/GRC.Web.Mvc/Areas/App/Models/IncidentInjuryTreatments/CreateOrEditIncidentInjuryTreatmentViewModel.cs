using GRC.Inspection.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentInjuryTreatments
{
    public class CreateOrEditIncidentInjuryTreatmentViewModel
    {
       public CreateOrEditIncidentInjuryTreatmentDto IncidentInjuryTreatment { get; set; }

	   		public string IncidentInjuryEmployeeName { get; set;}

		public string IncidentTreatmentName { get; set;}


       public List<IncidentInjuryTreatmentIncidentInjuryLookupTableDto> IncidentInjuryTreatmentIncidentInjuryList { get; set;}

public List<IncidentInjuryTreatmentIncidentTreatmentLookupTableDto> IncidentInjuryTreatmentIncidentTreatmentList { get; set;}


	   public bool IsEditMode => IncidentInjuryTreatment.Id.HasValue;
    }
}