using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BCExerciseDto : EntityDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public DateTime? ScheduledDate { get; set; }

        public int? Duration { get; set; }

        public string Objectives { get; set; }

        public string Scope { get; set; }

        public string Scenario { get; set; }

        public string Criteria { get; set; }

        public string Participants { get; set; }

        public string Resources { get; set; }

        public string Notes { get; set; }

        public int? ExerciseTypeId { get; set; }

        public int? DifficultyTypeId { get; set; }

    }
}