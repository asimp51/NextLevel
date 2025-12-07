using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.RiskManagement
{
	[Table("RiskMatrixes")]
    public class RiskMatrix : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

        public int? Type { get; set; }

        public virtual string Name { get; set; }
		
		public virtual bool IsDefault { get; set; }
        public string JsonData { get; set; }
        public virtual long? OrganizationUnitId { get; set; }

        [ForeignKey("OrganizationUnitId")]
        public OrganizationUnit OrganizationUnitFk { get; set; }


    }
}