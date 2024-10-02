using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.RiskManagement
{
	[Table("Likelihoods")]
    public class Likelihood : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
		public int? RiskMatrixId { get; set; }


		[Required]
		public virtual string Name { get; set; }
		
		public virtual string Description { get; set; }

        public virtual decimal? Percentage { get; set; }

    }
}