using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRC.LookUps
{
	[Table("tblTeams")]
    public class TblTeam : CreationAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
        public int? LocationId { get; set; }

        [ForeignKey("ManagerId")]
        public User ManagerToFk { get; set; }
        public virtual long? ManagerId { get; set; }

        public virtual string TeamName { get; set; }

        public virtual string TeamMembers { get; set; }
        public virtual string Description { get; set; }
        public virtual string RolesAndResponsilities { get; set; }




    }
}