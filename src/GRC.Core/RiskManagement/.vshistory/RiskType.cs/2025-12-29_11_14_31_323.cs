using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Castle.MicroKernel.Registration;
using System.Collections.Generic;
using Abp.Organizations;

namespace GRC.RiskManagement
{
	[Table("RiskTypes")]
    public class RiskType : FullAuditedEntity , IMayHaveTenant, IMayHaveOrganizationUnit
    {
			public int? TenantId { get; set; }

        public virtual long? OrganizationUnitId { get; set; }

        [ForeignKey("OrganizationUnitId")]
        public OrganizationUnit OrganizationUnitFk { get; set; }
        public virtual string Title { get; set; }
		
		public virtual string Description { get; set; }
        public virtual string JsonQuestions { get; set; }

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
        public virtual DateTime? ActivationDate { get; set; }
        public virtual bool IsActive { get; set; }

        public virtual DateTime? PublishDate { get; set; }
        public virtual bool IsPublish { get; set; }
        public List<RiskAppetite> RiskAppetites { get; set; } = new List<RiskAppetite>();
        public List<RiskTypeExample> RiskTypeExamples { get; set; } = new List<RiskTypeExample>();


    }
}