
using System;
using Abp.Application.Services.Dto;

namespace GRC.HSE.Dtos
{
    public class HSESiteDto : EntityDto
    {
		public string SiteName { get; set; }

		public string Location { get; set; }

		public string FileName { get; set; }

		public string FileExtension { get; set; }

		public string FilePath { get; set; }

		public int? FileSize { get; set; }



    }
}