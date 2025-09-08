using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBCExerciseDto : EntityDto<int?>
    {

        [Required]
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

    public class CreateOrEditBCExerciseDto1 : EntityDto<int?>
    {
        public string Name { get; set; }

        public string Description { get; set; }
        public virtual DateTime? WalkThroughDate { get; set; }
        public DateTime? WalkThroughStartDate { get; set; }
        public DateTime? WalkThroughEndDate { get; set; }
        public virtual string Attendees { get; set; }

        public virtual string Facilitators { get; set; }
        public virtual long? FacilitatorId { get; set; }
        public virtual int? BCPlanId { get; set; }
        public virtual string BCPlanIds { get; set; }



        public virtual string SectionReviewJsonFields { get; set; }
        public virtual string GapIdentification { get; set; }
        public virtual int? Evaluation { get; set; }
        public virtual string Feedback { get; set; }
        public virtual string Suggestion { get; set; }

    }

}