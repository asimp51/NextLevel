using GRC.Inspection.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidendSubCosts
{
    public class CreateOrEditIncidendSubCostModalViewModel
    {
       public CreateOrEditIncidendSubCostDto IncidendSubCost { get; set; }

	   		public string IncidentCostHeadHeadName { get; set;}


       public List<IncidendSubCostIncidentCostHeadLookupTableDto> IncidendSubCostIncidentCostHeadList { get; set;}


	   public bool IsEditMode => IncidendSubCost.Id.HasValue;
    }
}