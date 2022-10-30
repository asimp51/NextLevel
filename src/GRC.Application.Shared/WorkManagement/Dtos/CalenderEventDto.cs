
using System;
using Abp.Application.Services.Dto;

namespace GRC.WorkManagement.Dtos
{
    public class CalenderEventDto : EntityDto
    {
		public string title { get; set; }

		public string description { get; set; }

		public DateTime event_start { get; set; }

		public DateTime? event_end { get; set; }

		public bool all_day { get; set; }


		 public int ProjectId { get; set; }

		 
    }
}