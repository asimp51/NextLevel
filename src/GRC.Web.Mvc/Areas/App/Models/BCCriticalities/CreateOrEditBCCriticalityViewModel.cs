using GRC.BCM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BCCriticalities
{
    public class CreateOrEditBCCriticalityModalViewModel
    {
        public CreateOrEditBCCriticalityDto BCCriticality { get; set; }

        public bool IsEditMode => BCCriticality.Id.HasValue;
    }
}