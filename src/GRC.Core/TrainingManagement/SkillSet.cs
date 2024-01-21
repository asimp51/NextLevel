using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.TrainingManagement
{
    [Table("SkillSets")]
    public class SkillSet : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual string Title { get; set; }

        public virtual int Target { get; set; }

        public virtual int TrainTo { get; set; }
        public virtual int CompetencyMatrixId { get; set; }


        public virtual int? SkillsetCategoryId { get; set; }

        [ForeignKey("SkillsetCategoryId")]
        public SkillsetCategory SkillsetCategoryFk { get; set; }
    }
}