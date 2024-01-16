using GRC.TrainingManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Trainings
{
    public class CreateOrEditTrainingModalViewModel
    {
        public CreateOrEditTrainingDto Training { get; set; }

        public bool IsEditMode => Training.Id.HasValue;
    }
}