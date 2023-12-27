using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
	[Table("LTAuditTypes")]
    public class LTAuditType : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

        public int? LocationId { get; set; }
        [StringLength(LTAuditTypeConsts.MaxAuditTypeNameLength, MinimumLength = LTAuditTypeConsts.MinAuditTypeNameLength)]
		public virtual string AuditTypeName { get; set; }
		

    }
}