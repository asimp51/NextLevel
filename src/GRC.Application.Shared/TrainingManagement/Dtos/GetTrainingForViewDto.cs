namespace GRC.TrainingManagement.Dtos
{
    public class GetTrainingForViewDto
    {
        public TrainingDto Training { get; set; }
        public virtual int RoleCount { get; set; }
        public virtual int TrainingCount { get; set; }

        public virtual int PersonnelCount { get; set; }
    }
}