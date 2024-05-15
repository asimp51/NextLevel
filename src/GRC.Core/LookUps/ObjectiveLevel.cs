using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
	[Table("ObjectiveLevels")]
    public class ObjectiveLevel : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

        public int? LocationId { get; set; }
        public virtual string LevelName { get; set; }
        public virtual bool IsStatic { get; set; }

        public virtual int? Type { get; set; }

    }
}