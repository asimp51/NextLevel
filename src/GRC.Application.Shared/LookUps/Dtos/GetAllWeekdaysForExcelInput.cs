using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllWeekdaysForExcelInput
    {
		public string Filter { get; set; }

		public string DayNameFilter { get; set; }


		 public string ProjectNameFilter { get; set; }

		 
    }
}