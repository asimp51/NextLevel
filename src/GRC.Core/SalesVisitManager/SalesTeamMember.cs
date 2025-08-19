using GRC.Authorization.Users;
using GRC.SalesVisitManager;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.SalesVisitManager
{
    [Table("SalesTeamMembers")]
    public class SalesTeamMember : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Role { get; set; }

        public virtual long UserId { get; set; }

        [ForeignKey("UserId")]
        public User UserFk { get; set; }

        public virtual int SalesTeamId { get; set; }

        [ForeignKey("SalesTeamId")]
        public SalesTeam SalesTeamFk { get; set; }

    }
}