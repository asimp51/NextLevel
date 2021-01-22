using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.FSMS.Master.Planning
{
	[Table("tblFSCompositionUnits")]
    public class TblFSCompositionUnit : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string CompositionUnitName { get; set; }
		

    }
}