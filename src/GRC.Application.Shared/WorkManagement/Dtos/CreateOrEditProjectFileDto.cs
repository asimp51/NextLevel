
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.WorkManagement.Dtos
{
    public class CreateOrEditProjectFileDto : EntityDto<int?>
    {

		public byte? Bytes { get; set; }
		
		
		public string FilePath { get; set; }
		
		
		public string FileExtension { get; set; }
		
		
		public string FileName { get; set; }
		
		
		public string FileSize { get; set; }
		
		
		 public int? ProjectId { get; set; }
		 
		 
    }
}