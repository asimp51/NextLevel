using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.InternalAudit
{
	[Table("ChecklistQuestions")]
    public class ChecklistQuestion : AuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int ChecklistMasterId { get; set; }
		
		[StringLength(ChecklistQuestionConsts.MaxQuestionLength, MinimumLength = ChecklistQuestionConsts.MinQuestionLength)]
		public virtual string Question { get; set; }
		
		[StringLength(ChecklistQuestionConsts.MaxClauseNoLength, MinimumLength = ChecklistQuestionConsts.MinClauseNoLength)]
		public virtual string ClauseNo { get; set; }
		

    }
}