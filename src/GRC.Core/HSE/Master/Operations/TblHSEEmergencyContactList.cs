using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE.Master.Operations
{
	[Table("tblHSEEmergencyContactLists")]
    public class TblHSEEmergencyContactList : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string EmergencyContactListName { get; set; }
		
		[Required]
		public virtual string ContactNumber { get; set; }
		

		public virtual int EmergencyTypeId { get; set; }
		
        [ForeignKey("EmergencyTypeId")]
		public TblHSEEmergencyType EmergencyTypeFk { get; set; }
		
		public virtual int? EmergencyContactCategoryId { get; set; }
		
        [ForeignKey("EmergencyContactCategoryId")]
		public TblHSEEmergencyContactCategory EmergencyContactCategoryFk { get; set; }
		
    }
}