
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class ChecklistMasterDto : EntityDto
    {
        public string MainClauseTitle { get; set; }

        public int ManagementSystemTypeId { get; set; }

        public int Count { get; set; }
        public List<ChecklistSubClauseDto> ChecklistSubClauses { get; set; }

        public int ChecklistDetailId { get; set; }



    }
}