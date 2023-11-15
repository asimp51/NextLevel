using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Authorization;

namespace GRC.Common
{
    [Table("RecordPermissions")]
    public class RecordPermission : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual int? RecordId { get; set; }

        public virtual int ModuleId { get; set; }

       
        public virtual string NotifiedUsers { get; set; }


        public virtual long PermissionId { get; set; }

        [ForeignKey("PermissionId")]
        public PermissionSetting PermissionFk { get; set; }

    }
}