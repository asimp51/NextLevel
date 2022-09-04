
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentFileDto : EntityDto<int?>
    {

		public string FilePath { get; set; }
		
		
		public int Status { get; set; }
		
		
		public string FileExtension { get; set; }
		
		
		public string FileName { get; set; }
		
		
		public decimal FileSize { get; set; }
		
		
		 public int? IncidentId { get; set; }

		
	}
}