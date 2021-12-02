using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Dtos
{
    public class GetAllHSESitesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string SiteNameFilter { get; set; }

		public string LocationFilter { get; set; }

		public string FileNameFilter { get; set; }

		public string FileExtensionFilter { get; set; }

		public string FilePathFilter { get; set; }

		public int? MaxFileSizeFilter { get; set; }
		public int? MinFileSizeFilter { get; set; }



    }
}