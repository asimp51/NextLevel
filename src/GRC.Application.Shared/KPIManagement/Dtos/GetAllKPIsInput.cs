using Abp.Application.Services.Dto;
using System;

namespace GRC.KPIManagement.Dtos
{
    public class GetAllKPIsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string KPINameFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public int? MaxFrequencyFilter { get; set; }
        public int? RiskId { get; set; }

        public int? MinFrequencyFilter { get; set; }

        public int? MaxMetricFilter { get; set; }
        public int? MinMetricFilter { get; set; }

        public int? MaxVisualizationFilter { get; set; }
        public int? MinVisualizationFilter { get; set; }

        public decimal? MaxStartValueFilter { get; set; }
        public decimal? MinStartValueFilter { get; set; }

        public decimal? MaxTargetValueFilter { get; set; }
        public decimal? MinTargetValueFilter { get; set; }

        public int? MaxThresholdsStartFilter { get; set; }
        public int? MinThresholdsStartFilter { get; set; }

        public int? MaxThresholdsEndFilter { get; set; }
        public int? MinThresholdsEndFilter { get; set; }

        public string OrganizationUnitDisplayNameFilter { get; set; }

    }
}