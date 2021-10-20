
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.DocumentControl.Dtos
{
    public class DocumentProcessDto : EntityDto
    {
		public string ProcessName { get; set; }


		 public int? DocumentManagementId { get; set; }

        public List<DocumentActivityDto> DocumentActivities { get; set; }

    }
}