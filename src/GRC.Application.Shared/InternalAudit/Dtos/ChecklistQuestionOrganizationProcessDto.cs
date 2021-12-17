
using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class ChecklistQuestionOrganizationProcessDto : EntityDto
    {
		public int ChecklistQuestionId { get; set; }

		public int OrganizationProcessId { get; set; }
        public string OrganizationProcess { get; set; }
        public string OrganizationProcessName { get; set; }

        public int Count { get; set; }


    }
}