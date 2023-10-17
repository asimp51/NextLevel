using GRC.RiskManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace GRC.RiskManagement
{
	[Table("RiskActivities")]
    public class RiskActivity : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Activity { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        public virtual int? ActiviyType { get; set; }
		
		public virtual string Impact { get; set; }

        public virtual int? RiskTypeId { get; set; }

        public virtual int? RiskId { get; set; }
		
        [ForeignKey("RiskId")]
		public Risk RiskFk { get; set; }

		public virtual List<RiskHazard> RiskHazards { get; set; }


	}
}