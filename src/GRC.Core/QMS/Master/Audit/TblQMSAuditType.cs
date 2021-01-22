using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.QMS.Master.Audit
{
	[Table("tblQMSAuditTypes")]
    public class TblQMSAuditType : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[StringLength(TblQMSAuditTypeConsts.MaxAuditTypeNameLength, MinimumLength = TblQMSAuditTypeConsts.MinAuditTypeNameLength)]
		public virtual string AuditTypeName { get; set; }
		

    }
}