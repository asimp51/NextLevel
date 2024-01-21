using System.Collections.Generic;

namespace GRC.TrainingManagement.Dtos
{
    public class GetSkillSetTrainingForViewDto
    {
        public SkillSetTrainingDto SkillSetTraining { get; set; }
        public List<SkillSetTrainingDto> SkillSetTrainings { get; set; }

        public List<SkillSetTrainingTrainingLookupTableDto> TrainingList { get; set; }
        public string SkillSetTitle { get; set; }

        public string TrainingTitle { get; set; }

    }
}