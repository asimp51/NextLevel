using Abp.Application.Services.Dto;
using System;

namespace GRC.KPIManagement.Dtos
{
    public class GetAllKPICategoriesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string NameFilter { get; set; }

        public string DescriptionFilter { get; set; }

    }
}