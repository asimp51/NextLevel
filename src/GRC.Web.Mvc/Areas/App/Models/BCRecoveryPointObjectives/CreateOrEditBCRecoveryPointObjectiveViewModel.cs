using GRC.BCM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BCRecoveryPointObjectives
{
    public class CreateOrEditBCRecoveryPointObjectiveModalViewModel
    {
        public CreateOrEditBCRecoveryPointObjectiveDto BCRecoveryPointObjective { get; set; }

        public bool IsEditMode => BCRecoveryPointObjective.Id.HasValue;
    }
}