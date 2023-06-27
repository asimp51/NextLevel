using System;
using Abp.Application.Services.Dto;

namespace GRC.DocumentControl.Dtos
{
    public class FormEntryDto : AuditedEntityDto
    {
        public string JsonData { get; set; }
		public virtual string FormName { get; set; }
		public virtual int? IsApproved { get; set; }
		public int FormBuilderId { get; set; }

    }
}