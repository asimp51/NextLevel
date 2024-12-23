using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBCSoftwaresInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string ApplicationNameFilter { get; set; }

        public int? MaxIsCriticalFilter { get; set; }
        public int? MinIsCriticalFilter { get; set; }

        public string VendorSupplierNameFilter { get; set; }

    }
}