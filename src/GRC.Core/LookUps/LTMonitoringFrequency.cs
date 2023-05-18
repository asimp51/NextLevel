using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
	[Table("LTMonitoringFrequencies")]
    public class LTMonitoringFrequency : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string FrequencyName { get; set; }

        public virtual bool IsStatic { get; set; }

    }
}