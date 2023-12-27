using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.DocumentControl
{
	[Table("MediaTypes")]
    public class MediaType : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

        public int? LocationId { get; set; }
        public virtual string MediaTypeName { get; set; }
        public virtual bool IsStatic { get; set; }


    }
}