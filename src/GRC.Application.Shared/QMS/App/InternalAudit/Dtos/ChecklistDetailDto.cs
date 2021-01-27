
using System;
using Abp.Application.Services.Dto;

namespace GRC.QMS.App.InternalAudit.Dtos
{
    public class ChecklistDetailDto : EntityDto
    {
		public string ChecklistName { get; set; }

		public string Description { get; set; }



    }
}