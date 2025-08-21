using GRC.BCM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BCRevoveryStrategies
{
    public class CreateOrEditBCRevoveryStrategyModalViewModel
    {
        public CreateOrEditBCRevoveryStrategyDto BCRevoveryStrategy { get; set; }

        public bool IsEditMode => BCRevoveryStrategy.Id.HasValue;
    }
}