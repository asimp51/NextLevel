using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBIDepartmentsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string DescriptionFilter { get; set; }

        public string LocationFilter { get; set; }

        public int? MaxStaffCountFilter { get; set; }
        public int? MinStaffCountFilter { get; set; }

        public string BusinessImpactTitleFilter { get; set; }

        public string OrganizationUnitDisplayNameFilter { get; set; }

        public string UserNameFilter { get; set; }

        public string UserName2Filter { get; set; }

    }
}