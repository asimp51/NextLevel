
using System;
using Abp.Application.Services.Dto;

namespace GRC.LookUps.Dtos
{
    public class WeekdayDto : EntityDto
    {
		public string DayName { get; set; }

        public  int DayCode { get; set; }

        public int? ProjectId { get; set; }

		 
    }
}