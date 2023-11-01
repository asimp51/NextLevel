using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Common
{
    [Table("RecordPermissions")]
    public class RecordPermission : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual int? RecordId { get; set; }

        public virtual int ModuleId { get; set; }

        public virtual bool View { get; set; }

        public virtual bool Edit { get; set; }

        public virtual bool Create { get; set; }

        public virtual bool Delete { get; set; }

        public virtual string NotifiedUsers { get; set; }

        public virtual bool Filled { get; set; }

        public virtual bool Edited { get; set; }

        public virtual long UserId { get; set; }

        [ForeignKey("UserId")]
        public User UserFk { get; set; }

    }
}