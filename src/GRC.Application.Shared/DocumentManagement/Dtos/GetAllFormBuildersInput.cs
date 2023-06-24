using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentManagement.Dtos
{
    public class GetAllFormBuildersInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string NameFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public string JsonDataFilter { get; set; }

        public int? MaxIsApprovedFilter { get; set; }
        public int? MinIsApprovedFilter { get; set; }

        public string OrganizationUnitDisplayNameFilter { get; set; }

    }
}