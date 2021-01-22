using GRC.ISMS.Master;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.ISMS.Master
{
	[Table("tblITIncidentSubCategories")]
    public class TblITIncidentSubCategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string IncidentSubCategory { get; set; }
		

		public virtual int IncidentCategoryId { get; set; }
		
        [ForeignKey("IncidentCategoryId")]
		public TblITIncidentCategory IncidentCategoryFk { get; set; }
		
    }
}