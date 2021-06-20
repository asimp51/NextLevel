
using System;
using Abp.Application.Services.Dto;

namespace GRC.LookUps.Dtos
{
    public class WeekdayDto : EntityDto
    {
		public string DayName { get; set; }

		public int? MasterRecordId { get; set; }

		public int? ModuleId { get; set; }

		public string ModuleName { get; set; }

		public int? DayId { get; set; }



    }
}