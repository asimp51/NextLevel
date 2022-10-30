using GRC.WorkManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.WorkManagement
{
	[Table("CalenderEvents")]
    public class CalenderEvent : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string title { get; set; }
		
		public virtual string description { get; set; }
		
		public virtual DateTime event_start { get; set; }
		
		public virtual DateTime? event_end { get; set; }
		
		public virtual bool all_day { get; set; }
		

		public virtual int ProjectId { get; set; }
		
        [ForeignKey("ProjectId")]
		public Project ProjectFk { get; set; }
		
    }
}