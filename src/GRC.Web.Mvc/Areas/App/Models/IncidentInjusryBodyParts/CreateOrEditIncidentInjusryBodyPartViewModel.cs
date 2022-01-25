using GRC.Inspection.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentInjusryBodyParts
{
    public class CreateOrEditIncidentInjusryBodyPartViewModel
    {
       public CreateOrEditIncidentInjusryBodyPartDto IncidentInjusryBodyPart { get; set; }

	   		public string IncidentInjuryDescription { get; set;}

		public string BodyPartBodyName { get; set;}


       public List<IncidentInjusryBodyPartIncidentInjuryLookupTableDto> IncidentInjusryBodyPartIncidentInjuryList { get; set;}

public List<IncidentInjusryBodyPartBodyPartLookupTableDto> IncidentInjusryBodyPartBodyPartList { get; set;}


	   public bool IsEditMode => IncidentInjusryBodyPart.Id.HasValue;
    }
}