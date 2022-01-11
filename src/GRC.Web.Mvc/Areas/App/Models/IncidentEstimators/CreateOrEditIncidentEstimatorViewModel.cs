using GRC.Inspection.Dtos;

using Abp.Extensions;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.IncidentEstimators
{
    public class CreateOrEditIncidentEstimatorModalViewModel
    {
       public CreateOrEditIncidentEstimatorDto IncidentEstimator { get; set; }

        public CreateOrEditIncidentCostHeadDto IncidentCostHead { get; set; }

        public List<CreateOrEditIncidendSubCostDto> IncidendSubCost { get; set; }
        public List<CreateOrEditIncidentOtherCostDto> IncidentOtherCost { get; set; }

        public bool IsEditMode => IncidentEstimator.Id.HasValue;
    }
}