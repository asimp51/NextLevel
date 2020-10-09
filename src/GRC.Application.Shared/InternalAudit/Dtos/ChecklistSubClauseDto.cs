
using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class ChecklistSubClauseDto : EntityDto
    {
		public string SubClause { get; set; }

		public int ChecklistMasterId { get; set; }



    }
}