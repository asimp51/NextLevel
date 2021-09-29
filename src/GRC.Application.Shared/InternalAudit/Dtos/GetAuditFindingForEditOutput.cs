using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class GetAuditFindingForEditOutput
    {
		public CreateOrEditAuditFindingDto AuditFinding { get; set; }

		public string ChecklistQuestionQuestion { get; set;}

		public string InternalAuditScheduleAuditPurpose { get; set;}


    }
}