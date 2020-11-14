using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.ObjectiveManagement
{
	[Table("Objectives")]
    public class Objective : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int ObjectiveLevelId { get; set; }
		
		public virtual long DepartmentId { get; set; }
		
		public virtual int ProcessId { get; set; }
		
		public virtual int Responsibility { get; set; }
		
		public virtual string Description { get; set; }
		
		public virtual int MonitoringId { get; set; }
		

    }
}