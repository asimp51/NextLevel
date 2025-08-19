using Abp.Application.Services.Dto;
using System;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetAllSalesServicesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string NameFilter { get; set; }

        public string CategoryFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public int? IsActiveFilter { get; set; }

    }
}