using GRC.LookUps;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("IncidentCosts")]
    public class IncidentCost : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual decimal? WorkerRate { get; set; }
		
		public virtual decimal? SupervisorRate { get; set; }
		
		public virtual decimal? ManagerRate { get; set; }
		
		public virtual decimal? ExecutiveManagement { get; set; }
		
		public virtual bool IsActive { get; set; }
		

		public virtual int? CountryId { get; set; }
		
        [ForeignKey("CountryId")]
		public Country CountryFk { get; set; }
		
    }
}