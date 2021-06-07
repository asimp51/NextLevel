using GRC.LookUps;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Lookups
{
	[Table("tblTeamMembers")]
    public class TblTeamMember : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual long UserId { get; set; }
		

		public virtual int? TblTeamId { get; set; }
		
        [ForeignKey("TblTeamId")]
		public TblTeam TblTeamFk { get; set; }
		
    }
}