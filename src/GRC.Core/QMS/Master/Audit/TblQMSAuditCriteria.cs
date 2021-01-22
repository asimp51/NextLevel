using GRC.LookUps;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.QMS.Master.Audit
{
	[Table("tblQMSAuditCriterias")]
    public class TblQMSAuditCriteria : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[StringLength(TblQMSAuditCriteriaConsts.MaxAuditCriteriaNameLength, MinimumLength = TblQMSAuditCriteriaConsts.MinAuditCriteriaNameLength)]
		public virtual string AuditCriteriaName { get; set; }
		

		public virtual int AuditTypeId { get; set; }
		
        [ForeignKey("AuditTypeId")]
		public LTAuditType AuditTypeFk { get; set; }
		
    }
}