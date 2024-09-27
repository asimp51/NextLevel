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

        public virtual int? Min { get; set; }

        public virtual int? Max { get; set; }
        public virtual int? Currency { get; set; }

        public virtual string CurrencyName { get; set; }
        public virtual decimal? Capital { get; set; }
        public virtual decimal? Impact { get; set; }


    }
}