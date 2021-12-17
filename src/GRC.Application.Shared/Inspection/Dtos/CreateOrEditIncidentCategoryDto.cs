
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentCategoryDto : EntityDto<int?>
    {

		[Required]
		public string CategoryName { get; set; }
		
		
		public string Fonticon { get; set; }
		
		
		public bool IsShow { get; set; }
		
		
		public bool Favorite { get; set; }
		
		
		public bool LinkedImage { get; set; }
		
		

    }
}