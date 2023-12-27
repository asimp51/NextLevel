using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.DocumentControl
{
	[Table("DocumentCategories")]
    public class DocumentCategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
        public int? LocationId { get; set; }

        public virtual string DocumentCategoryName { get; set; }

        public virtual bool IsStatic { get; set; }

    }
}