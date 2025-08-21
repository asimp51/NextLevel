using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace GRC.InternalAudit
{
	[Table("ChecklistSubClauses")]
    public class ChecklistSubClause : FullAuditedEntity, IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[StringLength(ChecklistSubClauseConsts.MaxSubClauseLength, MinimumLength = ChecklistSubClauseConsts.MinSubClauseLength)]
		public virtual string SubClause { get; set; }
		
		public virtual int ChecklistMasterId { get; set; }

		[ForeignKey("ChecklistMasterId")]
		public ChecklistMaster ChecklistMasterFk { get; set; }

		public virtual List<ChecklistQuestion> ChecklistQuestions { get; set; }

	}
}