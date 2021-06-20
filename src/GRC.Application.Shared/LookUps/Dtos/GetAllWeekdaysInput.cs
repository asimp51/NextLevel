using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllWeekdaysInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DayNameFilter { get; set; }

		public int? MaxMasterRecordIdFilter { get; set; }
		public int? MinMasterRecordIdFilter { get; set; }

		public int? MaxModuleIdFilter { get; set; }
		public int? MinModuleIdFilter { get; set; }

		public string ModuleNameFilter { get; set; }

		public int? MaxDayIdFilter { get; set; }
		public int? MinDayIdFilter { get; set; }



    }
}