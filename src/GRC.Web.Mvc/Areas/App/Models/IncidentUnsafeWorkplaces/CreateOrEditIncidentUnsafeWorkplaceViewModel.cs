using GRC.Inspection.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentUnsafeWorkplaces
{
    public class CreateOrEditIncidentUnsafeWorkplaceViewModel
    {
       public CreateOrEditIncidentUnsafeWorkplaceDto IncidentUnsafeWorkplace { get; set; }

	   		public string IncidentIncidentName { get; set;}

		public string IncidentUnsafeConditionName { get; set;}


       public List<IncidentUnsafeWorkplaceIncidentLookupTableDto> IncidentUnsafeWorkplaceIncidentList { get; set;}

public List<IncidentUnsafeWorkplaceIncidentUnsafeConditionLookupTableDto> IncidentUnsafeWorkplaceIncidentUnsafeConditionList { get; set;}


	   public bool IsEditMode => IncidentUnsafeWorkplace.Id.HasValue;
    }
}