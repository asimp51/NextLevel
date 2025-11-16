using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace GRC.InternalAudit
{
	[Table("ChecklistQuestions")]
    public class ChecklistQuestion : FullAuditedEntity, IMayHaveTenant 
	{
			public int? TenantId { get; set; }
			

		public virtual int ChecklistSubClauseId { get; set; }

        public  bool IsClauseQuestion { get; set; }

        [StringLength(ChecklistQuestionConsts.MaxQuestionLength, MinimumLength = ChecklistQuestionConsts.MinQuestionLength)]
		public virtual string Question { get; set; }
        public virtual string ProcessIds { get; set; }

        

        [ForeignKey("ChecklistSubClauseId")]
		public ChecklistSubClause ChecklistSubClauseFk { get; set; }

		public virtual List<ChecklistQuestionOrganizationProcess> ChecklistQuestionOrganizationProcesses { get; set; }


	}
}