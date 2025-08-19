using Abp.Application.Services.Dto;
using System;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetAllSalesWeeklyPlanItemsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public DateTime? MaxPlannedDateFilter { get; set; }
        public DateTime? MinPlannedDateFilter { get; set; }

        public DateTime? MaxPlannedTimeFilter { get; set; }
        public DateTime? MinPlannedTimeFilter { get; set; }

        public int? MaxVisitTypeFilter { get; set; }
        public int? MinVisitTypeFilter { get; set; }

        public int? IsCompletedFilter { get; set; }

        public string NotesFilter { get; set; }

        public string SalesVisitNotesFilter { get; set; }

        public string SalesWeeklyPlanNotesFilter { get; set; }

        public string SalesCompanyNameFilter { get; set; }

    }
}