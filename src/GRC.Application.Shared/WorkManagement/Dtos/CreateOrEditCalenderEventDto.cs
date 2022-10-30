
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.WorkManagement.Dtos
{
    public class CreateOrEditCalenderEventDto : EntityDto<int?>
    {

		public string title { get; set; }
		
		
		public string description { get; set; }
		
		
		public DateTime event_start { get; set; }
		
		
		public DateTime? event_end { get; set; }
		
		
		public bool all_day { get; set; }
		
		
		 public int ProjectId { get; set; }
		 
		 
    }
}