using GRC.Inspection.Dtos;

using Abp.Extensions;
using GRC.Web.Areas.App.Models.IncidendSubCosts;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.IncidentCostHeads
{
    public class CreateOrEditIncidentCostHeadViewModel
    {
       public CreateOrEditIncidentCostHeadDto IncidentCostHead { get; set; }

        public List<CreateOrEditIncidendSubCostDto> IncidendSubCost { get; set; }
        public List<CreateOrEditIncidentOtherCostDto> IncidentOtherCost { get; set; }


        public bool IsEditMode => IncidentCostHead.Id.HasValue;
    }
}