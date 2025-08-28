using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
	[Table("tblTeams")]
    public class TblTeam : CreationAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
        public int? LocationId { get; set; }

        public virtual long? ManagerId { get; set; }

        public virtual string TeamName { get; set; }

        public virtual string TeamMembers { get; set; }



    }
}