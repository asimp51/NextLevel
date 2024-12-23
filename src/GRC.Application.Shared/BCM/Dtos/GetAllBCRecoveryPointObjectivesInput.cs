using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBCRecoveryPointObjectivesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string TitleFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public int? MaxRPONumberFilter { get; set; }
        public int? MinRPONumberFilter { get; set; }

        public int? MaxRPOSignFilter { get; set; }
        public int? MinRPOSignFilter { get; set; }

        public int? MaxRPORangeFilter { get; set; }
        public int? MinRPORangeFilter { get; set; }

    }
}