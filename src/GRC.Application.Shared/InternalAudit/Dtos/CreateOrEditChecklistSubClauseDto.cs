
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditChecklistSubClauseDto : EntityDto<int?>
    {

		[StringLength(ChecklistSubClauseConsts.MaxSubClauseLength, MinimumLength = ChecklistSubClauseConsts.MinSubClauseLength)]
		public string SubClause { get; set; }
		
		
		public int ChecklistMasterId { get; set; }
		
		

    }
}