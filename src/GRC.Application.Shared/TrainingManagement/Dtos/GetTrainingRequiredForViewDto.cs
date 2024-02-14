using System.Collections.Generic;

namespace GRC.TrainingManagement.Dtos
{
    public class GetTrainingRequiredForViewDto
    {
        public TrainingRequiredDto TrainingRequired { get; set; }
        public List<TrainingRequiredDto> TrainingRequireds { get; set; }

        public string UserName { get; set; }

    }
}