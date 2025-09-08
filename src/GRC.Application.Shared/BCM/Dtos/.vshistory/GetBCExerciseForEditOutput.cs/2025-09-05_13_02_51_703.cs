using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class GetBCExerciseForEditOutput
    {
        public CreateOrEditBCExerciseDto BCExercise { get; set; }
        public CreateOrEditBCExerciseDto1 ExecuteExercise { get; set; }

        public string ExerciseTypeTitle { get; set; }

        public string DifficultyTypeTitle { get; set; }

    }
}