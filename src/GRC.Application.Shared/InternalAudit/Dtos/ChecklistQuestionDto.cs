
using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class ChecklistQuestionDto : EntityDto
    {
		public int ChecklistMasterId { get; set; }

		public string Question { get; set; }

		public string ClauseNo { get; set; }



    }
}