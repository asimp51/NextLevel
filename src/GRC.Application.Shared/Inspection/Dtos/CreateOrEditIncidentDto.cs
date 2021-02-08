
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentDto : EntityDto<int?>
    {

		public int Priority { get; set; }
		
		
		public int Status { get; set; }
		
		
		public DateTime DueDate { get; set; }
		
		
		[Required]
		public string IncidentName { get; set; }
		
		
		public string IncidentDescription { get; set; }
		
		
		 public long Assignee { get; set; }
		 
		 		 public int IncidentCategoryId { get; set; }
		 
		 
    }
}