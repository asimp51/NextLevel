using GRC.Inspection.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentOtherCosts
{
    public class CreateOrEditIncidentOtherCostModalViewModel
    {
       public CreateOrEditIncidentOtherCostDto IncidentOtherCost { get; set; }

	   		public string IncidentCostHeadHeadName { get; set;}


       public List<IncidentOtherCostIncidentCostHeadLookupTableDto> IncidentOtherCostIncidentCostHeadList { get; set;}


	   public bool IsEditMode => IncidentOtherCost.Id.HasValue;
    }
}