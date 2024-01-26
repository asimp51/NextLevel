using GRC.TrainingManagement;
using GRC.Authorization.Roles;
using GRC.LookUps;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.TrainingManagement
{
    [Table("SkillSetRoles")]
    public class SkillSetRole : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual int SkillSetId { get; set; }

        [ForeignKey("SkillSetId")]
        public SkillSet SkillSetFk { get; set; }

        public virtual int? RoleId { get; set; }

        [ForeignKey("RoleId")]
        public Role RoleFk { get; set; }

        public virtual string RoleName { get; set; }

        public virtual int? LTDesignationId { get; set; }

        [ForeignKey("LTDesignationId")]
        public LTDesignation LTDesignationFk { get; set; }

        public virtual long? UserId { get; set; }

        [ForeignKey("UserId")]
        public User UserFk { get; set; }

    }
}