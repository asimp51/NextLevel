using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using GRC.Authorization.Users;

namespace GRC.SalesVisitManager
{
    [Table("AppSalesTeams")]
    public class SalesTeam : FullAuditedEntity<int>, IMayHaveTenant
    {
        public const int MaxNameLength = 200;

        public int? TenantId { get; set; }

        [Required]
        [StringLength(MaxNameLength)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public long? ManagerId { get; set; }

        [ForeignKey("ManagerId")]
        public virtual User Manager { get; set; }

        public virtual ICollection<SalesTeamMember> SalesTeamMembers { get; set; }

        public SalesTeam()
        {
            IsActive = true;
        }
    }
}