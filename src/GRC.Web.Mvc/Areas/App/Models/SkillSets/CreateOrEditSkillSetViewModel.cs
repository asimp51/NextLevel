using GRC.TrainingManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SkillSets
{
    public class CreateOrEditSkillSetModalViewModel
    {
        public CreateOrEditSkillSetDto SkillSet { get; set; }

        public bool IsEditMode => SkillSet.Id.HasValue;
    }
}