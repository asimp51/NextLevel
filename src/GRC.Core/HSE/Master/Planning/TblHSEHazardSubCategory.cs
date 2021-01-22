using GRC.HSE.Master.Planning;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE.Master.Planning
{
	[Table("tblHSEHazardSubCategories")]
    public class TblHSEHazardSubCategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string HazardSubCategoryName { get; set; }
		

		public virtual int HazardCategoryId { get; set; }
		
        [ForeignKey("HazardCategoryId")]
		public TblHSEHazardCategory HazardCategoryFk { get; set; }
		
    }
}