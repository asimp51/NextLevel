using GRC.BCM;
using Abp.Organizations;
using GRC.Authorization.Users;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.BCM
{
    [Table("BIDepartments")]
    public class BIDepartment : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Description { get; set; }

        public virtual string Location { get; set; }

        public virtual int? StaffCount { get; set; }

        public virtual int BusinessImpactId { get; set; }

        [ForeignKey("BusinessImpactId")]
        public BusinessImpact BusinessImpactFk { get; set; }

        public virtual long? OrganizationUnitId { get; set; }

        [ForeignKey("OrganizationUnitId")]
        public OrganizationUnit OrganizationUnitFk { get; set; }

        public virtual long? PrimaryUserId { get; set; }

        [ForeignKey("PrimaryUserId")]
        public User PrimaryUserFk { get; set; }

        public virtual long? SecondaryUserId { get; set; }

        [ForeignKey("SecondaryUserId")]
        public User SecondaryUserFk { get; set; }

    }
}