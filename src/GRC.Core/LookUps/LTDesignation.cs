using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
	[Table("LTDesignations")]
    public class LTDesignation : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		[StringLength(LTDesignationConsts.MaxDesignationTitleLength, MinimumLength = LTDesignationConsts.MinDesignationTitleLength)]
		public virtual string DesignationTitle { get; set; }
		
		public virtual int ParentId { get; set; }
		

    }
}