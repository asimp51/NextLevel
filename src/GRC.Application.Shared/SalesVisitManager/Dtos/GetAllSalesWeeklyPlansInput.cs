using Abp.Application.Services.Dto;
using System;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetAllSalesWeeklyPlansInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public DateTime? MaxWeekStartDateFilter { get; set; }
        public DateTime? MinWeekStartDateFilter { get; set; }

        public DateTime? MaxWeekEndDateFilter { get; set; }
        public DateTime? MinWeekEndDateFilter { get; set; }

        public int? MaxDailyVisitTargetFilter { get; set; }
        public int? MinDailyVisitTargetFilter { get; set; }

        public int? MaxNewVisitRatioFilter { get; set; }
        public int? MinNewVisitRatioFilter { get; set; }

        public int? OptimizeRouteFilter { get; set; }

        public int? MaxStatusFilter { get; set; }
        public int? MinStatusFilter { get; set; }

        public string NotesFilter { get; set; }

        public string UserNameFilter { get; set; }

    }
}