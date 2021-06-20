using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
	[Table("Weekdays")]
    public class Weekday : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string DayName { get; set; }
		
		public virtual int? MasterRecordId { get; set; }
		
		public virtual int? ModuleId { get; set; }
		
		public virtual string ModuleName { get; set; }
		
		public virtual int? DayId { get; set; }
		

    }
}