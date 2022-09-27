using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Organizations;

namespace GRC.OrganizationContext
{
	[Table("InterestedParties")]
    public class InterestedParty : FullAuditedEntity , IMayHaveTenant, IMayHaveOrganizationUnit
	{
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string InterestedPartyName { get; set; }
		public virtual long? OrganizationUnitId { get; set; }

		[ForeignKey("OrganizationUnitId")]
		public OrganizationUnit OrganizationUnitFk { get; set; }

	}
}