
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentSubCategoryDto : EntityDto<int?>
    {

		public string Name { get; set; }
		
		
		public string Fonticon { get; set; }
		
		
		 public int? IncidentCategoryId { get; set; }
		 
		 
    }
}