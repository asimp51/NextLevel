using GRC.TrainingManagement;
using GRC.TrainingManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.TrainingManagement
{
    [Table("SkillSetTrainings")]
    public class SkillSetTraining : Entity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual bool IsRequired { get; set; }

        public virtual DateTime? ExpiryDate { get; set; }

        public virtual int? SkillSetId { get; set; }

        [ForeignKey("SkillSetId")]
        public SkillSet SkillSetFk { get; set; }

        public virtual int? TrainingId { get; set; }

        [ForeignKey("TrainingId")]
        public Training TrainingFk { get; set; }

    }
}