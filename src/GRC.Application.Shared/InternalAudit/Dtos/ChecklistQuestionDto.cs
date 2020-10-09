
using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class ChecklistQuestionDto : EntityDto
    {
		public int ChecklistSubClauseId { get; set; }

		public string Question { get; set; }



    }
}