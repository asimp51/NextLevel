using GRC.TrainingManagement;
using GRC.Authorization.Roles;
using GRC.LookUps;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Organizations;

namespace GRC.TrainingManagement
{
    [Table("SkillSetRoles")]
    public class SkillSetRole : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual int SkillSetId { get; set; }

        [ForeignKey("SkillSetId")]
        public SkillSet SkillSetFk { get; set; }

        public virtual int? LTDesignationId { get; set; }

        [ForeignKey("LTDesignationId")]
        public LTDesignation LTDesignationFk { get; set; }

        public virtual long? UserId { get; set; }

        [ForeignKey("UserId")]
        public User UserFk { get; set; }

        public virtual long? OrganizationUnitId { get; set; }

        [ForeignKey("OrganizationUnitId")]
        public OrganizationUnit OrganizationUnitFk { get; set; }

        public virtual int? TrainingId { get; set; }

        [ForeignKey("TrainingId")]
        public Training TrainingFk { get; set; }

    }
}