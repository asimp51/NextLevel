using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;
using GRC.Authorization.Users;

namespace GRC.Common
{
    [Table("Dashboards")]
    [Audited]
    public class Dashboard : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual string Name { get; set; }
        public virtual string PageName { get; set; }

        public virtual byte[] DashboardData { get; set; }
        public virtual long? UserId { get; set; }

        [ForeignKey("UserId")]
        public User UserFk { get; set; }


    }
}