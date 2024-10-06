using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    public class GetAuditFindingForEditOutput
    {
		public CreateOrEditAuditFindingDto AuditFinding { get; set; }

		public string ChecklistQuestionQuestion { get; set;}

		public string OrganizationProcessOrganizationProcessName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		

	}
}