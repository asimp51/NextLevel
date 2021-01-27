
using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class ChecklistMasterDto : EntityDto
    {
		public string MainClauseTitle { get; set; }

		public int ManagementSystemTypeId { get; set; }

		public int ChecklistDetailId { get; set; }



    }
}