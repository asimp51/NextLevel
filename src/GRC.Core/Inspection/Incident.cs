using GRC.Authorization.Users;
using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("Incidents")]
    public class Incident : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int Priority { get; set; }
		
		public virtual int Status { get; set; }
		
		public virtual DateTime DueDate { get; set; }
		
		[Required]
		public virtual string IncidentName { get; set; }
		
		public virtual string IncidentDescription { get; set; }
		

		public virtual long Assignee { get; set; }
		
        [ForeignKey("Assignee")]
		public User AssigneeFk { get; set; }
		
		public virtual int IncidentCategoryId { get; set; }
		
        [ForeignKey("IncidentCategoryId")]
		public IncidentCategory IncidentCategoryFk { get; set; }
		
    }
}