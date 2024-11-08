using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.InternalAudit
{
	[Table("ChecklistQuestionOrganizationProcesses")]
    public class ChecklistQuestionOrganizationProcess : FullAuditedEntity, IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int ChecklistQuestionId { get; set; }
		
		public virtual int OrganizationProcessId { get; set; }

		[ForeignKey("ChecklistQuestionId")]
		public ChecklistQuestion ChecklistQuestionFk { get; set; }

		[ForeignKey("OrganizationProcessId")]
		public OrganizationProcess OrganizationProcessFk { get; set; }

	}
}