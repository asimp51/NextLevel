
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;

namespace GRC.QMS.App.InternalAudit.Dtos
{
    public class ChecklistDetailDto : EntityDto
    {
		public string ChecklistName { get; set; }

		public string Description { get; set; }
        public string FilePath { get; set; }

        public virtual bool IsProcess { get; set; }
        public virtual bool IsClause { get; set; }
        public List<ChecklistMasterDto> ChecklistMasters { get; set; }



    }
}