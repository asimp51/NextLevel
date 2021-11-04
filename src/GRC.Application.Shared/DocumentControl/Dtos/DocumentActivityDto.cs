
using System;
using Abp.Application.Services.Dto;

namespace GRC.DocumentControl.Dtos
{
    public class DocumentActivityDto : EntityDto
    {
		public string Activity { get; set; }

		public string ResponsibilityName { get; set; }

		public string Records { get; set; }

		public string Controls { get; set; }

		public string FilePath { get; set; }

		public string SubSectionNo { get; set; }


		 public int? DocumentProcessId { get; set; }

		 		 public int? DesignationId { get; set; }

		 
    }
}