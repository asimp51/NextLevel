using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentFilesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string FilePathFilter { get; set; }

		public int? MaxStatusFilter { get; set; }
		public int? MinStatusFilter { get; set; }

		public string FileExtensionFilter { get; set; }

		public string FileNameFilter { get; set; }

		public decimal? MaxFileSizeFilter { get; set; }
		public decimal? MinFileSizeFilter { get; set; }


		 public string IncidentIncidentNameFilter { get; set; }

		 
    }
}