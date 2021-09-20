
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class ChecklistSubClauseDto : AuditedEntityDto
    {
		public string SubClause { get; set; }

		public int ChecklistMasterId { get; set; }
        public int Count { get; set; }

        public List<ChecklistQuestionDto> ChecklistQuestion { get; set; }
        public ChecklistQuestionDto ChecklistQuestions { get; set; }


    }
}