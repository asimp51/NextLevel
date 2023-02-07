using Abp.Application.Services.Dto;
using System;

namespace GRC.Common.Dtos
{
    public class GetAllApplicationRemindersInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public DateTime? MaxReminderDateFilter { get; set; }
		public DateTime? MinReminderDateFilter { get; set; }

		public string MessageFilter { get; set; }

		public int? MaxIsSingleFilter { get; set; }
		public int? MinIsSingleFilter { get; set; }

		public int? MaxRecordIdFilter { get; set; }
		public int? MinRecordIdFilter { get; set; }

		public int? MaxModuleIdFilter { get; set; }
		public int? MinModuleIdFilter { get; set; }

		public string EmailFilter { get; set; }


		 public string TblTeamTeamNameFilter { get; set; }

		 
    }
}