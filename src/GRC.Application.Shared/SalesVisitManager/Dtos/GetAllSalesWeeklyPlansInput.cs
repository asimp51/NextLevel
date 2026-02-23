using Abp.Application.Services.Dto;
using System;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetAllSalesWeeklyPlansInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public DateTime? MaxStartDateFilter { get; set; }
        public DateTime? MinStartDateFilter { get; set; }

        public DateTime? MaxEndDateFilter { get; set; }
        public DateTime? MinEndDateFilter { get; set; }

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