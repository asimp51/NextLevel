using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.RiskManagement
{
	[Table("RiskTypes")]
    public class RiskType : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Title { get; set; }
		
		public virtual string Description { get; set; }
		public virtual string HighAppetiteTitle { get; set; }
		public virtual string HighAppetiteDescription { get; set; }
		public virtual string HighAppetiteExample { get; set; }


		public virtual string ModerateAppetiteTitle { get; set; }
		public virtual string ModerateAppetiteDescription { get; set; }
		public virtual string ModerateAppetiteExample { get; set; }

        public virtual string ModerateHighAppetiteTitle { get; set; }
        public virtual string ModerateHighAppetiteDescription { get; set; }
        public virtual string ModerateHighAppetiteExample { get; set; }

        public virtual string LowAppetiteTitle { get; set; }
		public virtual string LowAppetiteDescription { get; set; }
		public virtual string LowAppetiteExample { get; set; }

        public virtual string LowMediumAppetiteTitle { get; set; }
        public virtual string LowMediumAppetiteDescription { get; set; }
        public virtual string LowMediumAppetiteExample { get; set; }

        public virtual bool IsStatic { get; set; }

    }
}