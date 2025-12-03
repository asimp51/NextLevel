
using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class AuditFindingDto : EntityDto
    {
		public int? Standard { get; set; }
        public virtual string NCStatement { get; set; }

        public string Requirement { get; set; }

		public string Finding { get; set; }

		public string Evidence { get; set; }

		public string FilePath { get; set; }

		public int? Classification { get; set; }

		public int? InternalAuditPlanId { get; set; }


		 public int? ChecklistQuestionId { get; set; }

		 		 public int? OrganizationProcessId { get; set; }

		 		 public long? OrganizationUnitId { get; set; }

		 
    }
}