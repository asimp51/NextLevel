using GRC.TrainingManagement.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SkillSetTrainings
{
    public class CreateOrEditSkillSetTrainingModalViewModel
    {
        public CreateOrEditSkillSetTrainingDto SkillSetTraining { get; set; }

        public string SkillSetTitle { get; set; }

        public string TrainingTitle { get; set; }

        public List<SkillSetTrainingSkillSetLookupTableDto> SkillSetTrainingSkillSetList { get; set; }

        public List<SkillSetTrainingTrainingLookupTableDto> SkillSetTrainingTrainingList { get; set; }

        public bool IsEditMode => SkillSetTraining.Id.HasValue;
    }
}