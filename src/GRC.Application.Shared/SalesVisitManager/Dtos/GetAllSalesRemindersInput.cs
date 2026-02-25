using Abp.Application.Services.Dto;
using System;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetAllSalesRemindersInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public int? MaxReminderTypeFilter { get; set; }
        public int? MinReminderTypeFilter { get; set; }

        public DateTime? MaxReminderDateFilter { get; set; }
        public DateTime? MinReminderDateFilter { get; set; }

        public string MessageFilter { get; set; }

        public int? MaxStatusFilter { get; set; }
        public int? MinStatusFilter { get; set; }

        public int? MaxPriorityFilter { get; set; }
        public int? MinPriorityFilter { get; set; }

        public int? MaxIsSingleFilter { get; set; }
        public int? MinIsSingleFilter { get; set; }

        public string EmailFilter { get; set; }

        public int? MaxRecurrenceTypeFilter { get; set; }
        public int? MinRecurrenceTypeFilter { get; set; }

        public DateTime? MaxRecurrenceEndDateFilter { get; set; }
        public DateTime? MinRecurrenceEndDateFilter { get; set; }

        public DateTime? MaxSnoozedUntilFilter { get; set; }
        public DateTime? MinSnoozedUntilFilter { get; set; }

        public DateTime? MaxCompletedDateFilter { get; set; }
        public DateTime? MinCompletedDateFilter { get; set; }

        public int? SalesVisitIdFilter { get; set; }

        public string SalesVisitNotesFilter { get; set; }

        public string SalesCompanyNameFilter { get; set; }

        public string SalesWeeklyPlanPlanNameFilter { get; set; }

        public string UserNameFilter { get; set; }

        public string SalesTeamNameFilter { get; set; }

        public string UserName2Filter { get; set; }

    }
}