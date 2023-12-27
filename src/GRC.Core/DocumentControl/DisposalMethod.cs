using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.DocumentControl
{
	[Table("DisposalMethods")]
    public class DisposalMethod : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
        public int? LocationId { get; set; }

        public virtual string DisposalMethodName { get; set; }

        public virtual bool IsStatic { get; set; }


    }
}