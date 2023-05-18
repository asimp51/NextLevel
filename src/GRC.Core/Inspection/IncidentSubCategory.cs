using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("IncidentSubCategories")]
    public class IncidentSubCategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Name { get; set; }
		
		public virtual string Fonticon { get; set; }
		

		public virtual int? IncidentCategoryId { get; set; }
		
        [ForeignKey("IncidentCategoryId")]
		public IncidentCategory IncidentCategoryFk { get; set; }
        public virtual bool IsStatic { get; set; }


    }
}