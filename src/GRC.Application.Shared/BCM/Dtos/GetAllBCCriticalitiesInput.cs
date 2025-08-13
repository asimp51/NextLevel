using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBCCriticalitiesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public int? MaxPriorityFilter { get; set; }
        public int? MinPriorityFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public bool? PrioritizeFilter { get; set; }

    }
}