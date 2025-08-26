using GRC.BCM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ExerciseTypes
{
    public class CreateOrEditExerciseTypeModalViewModel
    {
        public CreateOrEditExerciseTypeDto ExerciseType { get; set; }

        public bool IsEditMode => ExerciseType.Id.HasValue;
    }
}