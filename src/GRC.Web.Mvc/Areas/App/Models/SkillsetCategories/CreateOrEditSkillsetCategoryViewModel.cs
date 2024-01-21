using GRC.TrainingManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SkillsetCategories
{
    public class CreateOrEditSkillsetCategoryModalViewModel
    {
        public CreateOrEditSkillsetCategoryDto SkillsetCategory { get; set; }

        public bool IsEditMode => SkillsetCategory.Id.HasValue;
    }
}