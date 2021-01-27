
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
        public List<ChecklistMasterDto> ChecklistMasterList { get; set; }



    }
}