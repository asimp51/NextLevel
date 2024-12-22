using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBCResourcesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string ResourceCategoryFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public string SubcategoryFilter { get; set; }

        public string IconFilter { get; set; }

        public string ColorFilter { get; set; }

    }
}