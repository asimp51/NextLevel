using GRC.MOC.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskCategories
{
    public class CreateOrEditRiskCategoryModalViewModel
    {
        public CreateOrEditRiskCategoryDto RiskCategory { get; set; }

        public bool IsEditMode => RiskCategory.Id.HasValue;
    }
}