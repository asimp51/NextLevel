using GRC.Inspection.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentCosts
{
    public class CreateOrEditIncidentCostModalViewModel
    {
       public CreateOrEditIncidentCostDto IncidentCost { get; set; }

	   		public string Countrycurrency_name { get; set;}


       public List<IncidentCostCountryLookupTableDto> IncidentCostCountryList { get; set;}


	   public bool IsEditMode => IncidentCost.Id.HasValue;
    }
}