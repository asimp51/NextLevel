using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE.Master.Operations
{
	[Table("tblHSEEmergencyContactCategories")]
    public class TblHSEEmergencyContactCategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		[StringLength(TblHSEEmergencyContactCategoryConsts.MaxEmergencyContactCategoryNameLength, MinimumLength = TblHSEEmergencyContactCategoryConsts.MinEmergencyContactCategoryNameLength)]
		public virtual string EmergencyContactCategoryName { get; set; }
		
		public virtual bool IsActive { get; set; }
		

    }
}