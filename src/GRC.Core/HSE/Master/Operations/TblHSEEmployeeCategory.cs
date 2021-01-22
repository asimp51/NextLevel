using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE.Master.Operations
{
	[Table("tblHSEEmployeeCategories")]
    public class TblHSEEmployeeCategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string EmployeeCategoryName { get; set; }
		

    }
}