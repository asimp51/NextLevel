using GRC.Improvement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Improvement
{
	[Table("ProjectBudgets")]
    public class ProjectBudget : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Description { get; set; }
		
		public virtual decimal BudgetedAmount { get; set; }
		
		public virtual decimal? ActualAmount { get; set; }
		
		public virtual decimal? BalancedAmount { get; set; }
		
		public virtual int Currency { get; set; }
		
		public virtual string CurrencyName { get; set; }
		
		public virtual string FilePath { get; set; }
		
		public virtual string Comments { get; set; }
		

		public virtual int? ImprovementProjectId { get; set; }
		
        [ForeignKey("ImprovementProjectId")]
		public ImprovementProject ImprovementProjectFk { get; set; }
		
    }
}