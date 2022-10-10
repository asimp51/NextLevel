
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.WorkManagement.Dtos
{
    public class CreateOrEditProjectDto : EntityDto<int?>
    {

		public string Name { get; set; }
		
		
		public string Description { get; set; }
		
		
		public int? AccessType { get; set; }
		
		
		public string Icon { get; set; }
		
		
		public string Color { get; set; }
		
		
		public DateTime? Startdate { get; set; }
		
		
		public DateTime? Enddate { get; set; }
		
		

    }
}