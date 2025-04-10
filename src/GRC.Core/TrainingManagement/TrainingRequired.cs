using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.TrainingManagement
{
    [Table("TrainingRequireds")]
    public class TrainingRequired : AuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Title { get; set; }

        public virtual string Description { get; set; }

        public virtual int? SkillSetId { get; set; }

        [ForeignKey("SkillSetId")]
        public SkillSet SkillSetFk { get; set; }

        public virtual int? SkillSetResultId { get; set; }

        [ForeignKey("SkillSetResultId")]
        public SkillSetResult SkillSetResultFk { get; set; }
        public virtual long? UserId { get; set; }

        [ForeignKey("UserId")]
        public User UserFk { get; set; }

    }
}