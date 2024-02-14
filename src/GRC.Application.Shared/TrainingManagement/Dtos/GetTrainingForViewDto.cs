using System.Collections.Generic;

namespace GRC.TrainingManagement.Dtos
{
    public class GetTrainingForViewDto
    {
        public string SkillSet { get; set; }

        public TrainingDto Training { get; set; }
        public List<TrainingDto> Trainings { get; set; }

        public virtual int DesignationCount { get; set; }
        public virtual int DepartmentCount { get; set; }
        public virtual int UserTrainingCount { get; set; }
        public virtual int SkillSetCount { get; set; }


        public virtual int TrainingCount { get; set; }

        public virtual int PersonnelCount { get; set; }
    }
}