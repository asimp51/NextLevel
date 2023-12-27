using GRC.WorkManagement;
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

        public int? LocationId { get; set; }
        public virtual string DayName { get; set; }
		public virtual int DayCode { get; set; }


		public virtual int? ProjectId { get; set; }
		
        [ForeignKey("ProjectId")]
		public Project ProjectFk { get; set; }
		
    }
}