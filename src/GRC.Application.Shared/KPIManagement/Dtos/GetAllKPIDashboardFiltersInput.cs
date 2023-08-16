using Abp.Application.Services.Dto;
using System;

namespace GRC.KPIManagement.Dtos
{
    public class GetAllKPIDashboardFiltersInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public DateTime? MaxFirstStartDateFilter { get; set; }
        public DateTime? MinFirstStartDateFilter { get; set; }

        public DateTime? MaxSecondStartDateFilter { get; set; }
        public DateTime? MinSecondStartDateFilter { get; set; }

        public DateTime? MaxFirstEndDateFilter { get; set; }
        public DateTime? MinFirstEndDateFilter { get; set; }

        public DateTime? MaxSecondEndDateFilter { get; set; }
        public DateTime? MinSecondEndDateFilter { get; set; }

        public string UserListFilter { get; set; }

        public int? MaxChartTypeFilter { get; set; }
        public int? MinChartTypeFilter { get; set; }

        public int? MaxFrequencyFilter { get; set; }
        public int? MinFrequencyFilter { get; set; }

        public int? MaxFirstKPIIdFilter { get; set; }
        public int? MinFirstKPIIdFilter { get; set; }

        public int? MaxSecondKPIIdFilter { get; set; }
        public int? MinSecondKPIIdFilter { get; set; }

        public int? ShowTargetFilter { get; set; }

        public int? ShowAverageFilter { get; set; }

        public int? ShowValueFilter { get; set; }

        public string ShowComulativeFilter { get; set; }

        public int? InvertFilter { get; set; }

    }
}