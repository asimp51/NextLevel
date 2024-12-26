using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBusinessImpactsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string TitleFilter { get; set; }

        public DateTime? MaxNextReviewDateFilter { get; set; }
        public DateTime? MinNextReviewDateFilter { get; set; }

        public string MethodologyFilter { get; set; }

        public string PurposeFilter { get; set; }

        public string StepsFilter { get; set; }

        public string OrganizationUnitsFilter { get; set; }

    }
}