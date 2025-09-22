using Abp.Auditing;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Abp.Organizations;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRC.BCM
{
    [Table("BCExercises")]
    [Audited]
    public class BCExercise : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual string Name { get; set; }

        public virtual string Description { get; set; }

        public virtual DateTime? ScheduledDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public virtual DateTime? WalkThroughDate { get; set; }
        public DateTime? WalkThroughStartDate { get; set; }
        public DateTime? WalkThroughEndDate { get; set; }


        public virtual int? Duration { get; set; }
        public virtual int? DurationType { get; set; }

        public virtual string Objectives { get; set; }

        public virtual string Scope { get; set; }

        public virtual string Scenario { get; set; }

        public virtual string Criteria { get; set; }

        public virtual string Participants { get; set; }

        public virtual string Attendees { get; set; }

        public virtual string Facilitators { get; set; }
        public virtual long? FacilitatorId { get; set; }


        public virtual string Resources { get; set; }

        public virtual string Notes { get; set; }

        public virtual int? ExerciseTypeId { get; set; }

        [ForeignKey("ExerciseTypeId")]
        public ExerciseType ExerciseTypeFk { get; set; }

        public virtual int? DifficultyTypeId { get; set; }

        [ForeignKey("DifficultyTypeId")]
        public DifficultyType DifficultyTypeFk { get; set; }
        public virtual string JsonFields { get; set; }

        public virtual string TemplateJsonFields { get; set; }
        public virtual string SaveJsonFields { get; set; }
        public virtual int? BCPlanId { get; set; }
        public virtual string DynamicJson { get; set; }

        [ForeignKey("BCPlanId")]
        public BCPlan BCPlanFk { get; set; }
        public virtual string BCPlanIds { get; set; }

        public virtual string SectionReviewJsonFields { get; set; }
        public virtual string GapIdentification { get; set; }
        public virtual int? Evaluation { get; set; }
        public virtual string Feedback { get; set; }
        public virtual string Suggestion { get; set; }


    }
}