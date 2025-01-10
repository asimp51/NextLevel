using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBIProcessesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string TitleFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public string OrganizationUnitDisplayNameFilter { get; set; }

        public string BusinessImpactTitleFilter { get; set; }

    }
}