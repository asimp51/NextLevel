using GRC.RiskManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.EstimatesLossValues
{
    public class CreateOrEditEstimatesLossValueModalViewModel
    {
        public CreateOrEditEstimatesLossValueDto EstimatesLossValue { get; set; }

        public bool IsEditMode => EstimatesLossValue.Id.HasValue;
    }
}