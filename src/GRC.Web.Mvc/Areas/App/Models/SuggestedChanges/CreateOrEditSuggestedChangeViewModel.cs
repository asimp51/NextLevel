using GRC.Inspection.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SuggestedChanges
{
    public class CreateOrEditSuggestedChangeModalViewModel
    {
       public CreateOrEditSuggestedChangeDto SuggestedChange { get; set; }

	   		public string IncidentIncidentName { get; set;}


       public List<SuggestedChangeIncidentLookupTableDto> SuggestedChangeIncidentList { get; set;}


	   public bool IsEditMode => SuggestedChange.Id.HasValue;
    }
}