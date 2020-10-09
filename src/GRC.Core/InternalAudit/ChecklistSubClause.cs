using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.InternalAudit
{
	[Table("ChecklistSubClauses")]
    public class ChecklistSubClause : AuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[StringLength(ChecklistSubClauseConsts.MaxSubClauseLength, MinimumLength = ChecklistSubClauseConsts.MinSubClauseLength)]
		public virtual string SubClause { get; set; }
		
		public virtual int ChecklistMasterId { get; set; }
		

    }
}