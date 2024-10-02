using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.RiskManagement
{
	[Table("Consequences")]
    public class Consequence : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
		public int? RiskMatrixId { get; set; }


		public virtual string Name { get; set; }
		
		public virtual string Description { get; set; }

        public virtual decimal? Min { get; set; }

        public virtual decimal? Max { get; set; }
       


    }
}