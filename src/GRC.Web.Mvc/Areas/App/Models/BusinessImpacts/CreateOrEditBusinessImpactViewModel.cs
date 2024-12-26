using GRC.BCM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BusinessImpacts
{
    public class CreateOrEditBusinessImpactViewModel
    {
        public CreateOrEditBusinessImpactDto BusinessImpact { get; set; }

        public bool IsEditMode => BusinessImpact.Id.HasValue;
    }
}