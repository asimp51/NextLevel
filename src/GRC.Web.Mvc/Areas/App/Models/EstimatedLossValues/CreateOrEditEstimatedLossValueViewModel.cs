using GRC.RiskManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.EstimatedLossValues
{
    public class CreateOrEditEstimatedLossValueModalViewModel
    {
        public CreateOrEditEstimatedLossValueDto EstimatedLossValue { get; set; }

        public bool IsEditMode => EstimatedLossValue.Id.HasValue;
    }
}