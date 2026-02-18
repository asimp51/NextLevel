using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.SalesVisitManager
{
    [Table("SalesTeams")]
    public class SalesTeam : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual string Name { get; set; }

        public virtual string Description { get; set; }

        public virtual bool IsActive { get; set; }

        public virtual bool IsTeam { get; set; }

        public virtual int? SalesAreaId { get; set; }

        [ForeignKey("SalesAreaId")]
        public SalesArea SalesAreaFk { get; set; }

        public virtual long? ManagerId { get; set; }

        [ForeignKey("ManagerId")]
        public User ManagerFk { get; set; }

    }
}