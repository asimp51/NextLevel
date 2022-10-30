using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllWeekdaysInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DayNameFilter { get; set; }


		 public string ProjectNameFilter { get; set; }

		 
    }
}