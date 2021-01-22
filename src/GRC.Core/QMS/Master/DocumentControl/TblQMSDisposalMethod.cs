using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.QMS.Master.DocumentControl
{
	[Table("tblQMSDisposalMethods")]
    public class TblQMSDisposalMethod : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string DisposalMethodName { get; set; }
		

    }
}