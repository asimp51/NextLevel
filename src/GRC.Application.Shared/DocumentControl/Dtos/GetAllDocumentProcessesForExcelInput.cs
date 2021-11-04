using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllDocumentProcessesForExcelInput
    {
		public string Filter { get; set; }

		public string ProcessNameFilter { get; set; }

		public string SectionNoFilter { get; set; }


		 public string DocumentManagementDocumentNameFilter { get; set; }

		 
    }
}