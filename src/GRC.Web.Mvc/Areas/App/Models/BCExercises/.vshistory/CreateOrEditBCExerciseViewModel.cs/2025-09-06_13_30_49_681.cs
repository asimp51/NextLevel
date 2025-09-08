using GRC.BCM.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;
using static GRC.MRM.TodolistsAppService;
using GRC.MRM.Dtos;

namespace GRC.Web.Areas.App.Models.BCExercises
{
    public class CreateOrEditBCExerciseModalViewModel
    {
        public CreateOrEditBCExerciseDto BCExercise { get; set; }
        public CreateOrEditBCExerciseDto1 ExecuteExercise { get; set; }
        
        public string ExerciseTypeTitle { get; set; }

        public string DifficultyTypeTitle { get; set; }

        public List<BCExerciseExerciseTypeLookupTableDto> BCExerciseExerciseTypeList { get; set; }

        public List<BCExerciseDifficultyTypeLookupTableDto> BCExerciseDifficultyTypeList { get; set; }

        public List<BCExerciseBCPlanLookupTableDto> BCExerciseBCPlanList { get; set; }

        public IEnumerable<Employee> BCExerciseUserList { get; set; }

        public bool IsEditMode =>
            (BCExercise != null && BCExercise.Id.HasValue) ||
            (ExecuteExercise != null && ExecuteExercise.Id.HasValue);
    }
}