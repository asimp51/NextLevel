using GRC.Inspection.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentinjuryNatures
{
    public class CreateOrEditIncidentinjuryNatureViewModel
    {
       public CreateOrEditIncidentinjuryNatureDto IncidentinjuryNature { get; set; }

	   		public string InjuryNatureInjuryNatureName { get; set;}

		public string IncidentInjuryEmployeeName { get; set;}


       public List<IncidentinjuryNatureInjuryNatureLookupTableDto> IncidentinjuryNatureInjuryNatureList { get; set;}

public List<IncidentinjuryNatureIncidentInjuryLookupTableDto> IncidentinjuryNatureIncidentInjuryList { get; set;}


	   public bool IsEditMode => IncidentinjuryNature.Id.HasValue;
    }
}