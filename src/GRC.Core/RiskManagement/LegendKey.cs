using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.RiskManagement
{
	[Table("LegendKeys")]
    public class LegendKey : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

		public int? RiskMatrixId { get; set; }

		public virtual string Name { get; set; }
		
		public virtual string Description { get; set; }
		
		public virtual string Color { get; set; }
		
		public virtual bool IsActive { get; set; }
		
		public virtual int? Min { get; set; }
		
		public virtual int Max { get; set; }

        public virtual string MatrixValue { get; set; }
        public virtual string CellValue { get; set; }


    }
}