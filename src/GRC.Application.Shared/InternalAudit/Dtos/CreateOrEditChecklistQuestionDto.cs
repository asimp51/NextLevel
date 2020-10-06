
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditChecklistQuestionDto : EntityDto<int?>
    {

		public int ChecklistMasterId { get; set; }
		
		
		[StringLength(ChecklistQuestionConsts.MaxQuestionLength, MinimumLength = ChecklistQuestionConsts.MinQuestionLength)]
		public string Question { get; set; }
		
		
		[StringLength(ChecklistQuestionConsts.MaxClauseNoLength, MinimumLength = ChecklistQuestionConsts.MinClauseNoLength)]
		public string ClauseNo { get; set; }
		
		

    }
}