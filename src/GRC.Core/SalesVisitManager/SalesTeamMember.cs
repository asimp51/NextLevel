using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using GRC.Authorization.Users;

namespace GRC.SalesVisitManager
{
    [Table("AppSalesTeamMembers")]
    public class SalesTeamMember : FullAuditedEntity<int>, IMayHaveTenant
    {
        public const int MaxRoleLength = 50;

        public int? TenantId { get; set; }

        public virtual long UserId { get; set; }
        
        public virtual int SalesTeamId { get; set; }

        [StringLength(MaxRoleLength)]
        public virtual string Role { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("SalesTeamId")]
        public virtual SalesTeam SalesTeam { get; set; }
    }
}