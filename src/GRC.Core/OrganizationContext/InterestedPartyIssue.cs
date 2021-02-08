using GRC.OrganizationContext;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.OrganizationContext
{
	[Table("InterestedPartyIssues")]
    public class InterestedPartyIssue : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string Needs { get; set; }
		
		public virtual string Risk { get; set; }
		
		public virtual string Opportunity { get; set; }
		

		public virtual int? InterestedPartyId { get; set; }
		
        [ForeignKey("InterestedPartyId")]
		public InterestedParty InterestedPartyFk { get; set; }
		
    }
}