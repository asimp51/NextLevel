using Abp.Application.Services.Dto;
using System;

namespace GRC.WorkManagement.Dtos
{
    public class GetAllProjectFilesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
		public  int? ModuleId { get; set; }

		public  int? RecordId { get; set; }

		public byte? MaxBytesFilter { get; set; }
		public byte? MinBytesFilter { get; set; }

		public string FilePathFilter { get; set; }

		public string FileExtensionFilter { get; set; }

		public string FileNameFilter { get; set; }

		public string FileSizeFilter { get; set; }


		 public string ProjectNameFilter { get; set; }

		 
    }
}