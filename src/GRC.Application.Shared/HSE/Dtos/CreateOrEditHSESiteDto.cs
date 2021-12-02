
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Dtos
{
    public class CreateOrEditHSESiteDto : EntityDto<int?>
    {

		public string SiteName { get; set; }
		
		
		public string Location { get; set; }

		public  string Longitude { get; set; }
		public  string Latitude { get; set; }
		public string FileName { get; set; }
		
		
		public string FileExtension { get; set; }
		
		
		public string FilePath { get; set; }
		
		
		public int? FileSize { get; set; }
		
		

    }
}