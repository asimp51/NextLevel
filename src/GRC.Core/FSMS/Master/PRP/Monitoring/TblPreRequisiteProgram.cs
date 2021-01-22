using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.FSMS.Master.PRP.Monitoring
{
	[Table("tblPreRequisitePrograms")]
    public class TblPreRequisiteProgram : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string NameofthePreRequisiteprogram { get; set; }
		

    }
}