
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditAuditFindingDto : EntityDto<int?>
    {

		public string Standard { get; set; }
		
		
		public string Requirement { get; set; }
		
		
		public string Finding { get; set; }
		
		
		public string Evidence { get; set; }
		
		
		public string FilePath { get; set; }
		
		
		public int? Classification { get; set; }
		
		
		 public int? ChecklistQuestionId { get; set; }
		 
		 		 public int? InternalAuditScheduleId { get; set; }
		 
		 
    }
}