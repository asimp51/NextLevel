using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBCExercisesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string NameFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public DateTime? MaxScheduledDateFilter { get; set; }
        public DateTime? MinScheduledDateFilter { get; set; }

        public int? MaxDurationFilter { get; set; }
        public int? MinDurationFilter { get; set; }

        public string ObjectivesFilter { get; set; }

        public string ScopeFilter { get; set; }

        public string ScenarioFilter { get; set; }

        public string CriteriaFilter { get; set; }

        public string ParticipantsFilter { get; set; }

        public string ResourcesFilter { get; set; }

        public string NotesFilter { get; set; }

        public string ExerciseTypeTitleFilter { get; set; }

        public string DifficultyTypeTitleFilter { get; set; }

    }
}