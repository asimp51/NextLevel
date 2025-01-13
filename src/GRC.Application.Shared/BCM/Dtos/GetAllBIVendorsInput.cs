using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBIVendorsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string NondeliveryConsequencesFilter { get; set; }

        public int? MaxSLAFilter { get; set; }
        public int? MinSLAFilter { get; set; }

        public string BIProcessTitleFilter { get; set; }

        public string VendorSupplierNameFilter { get; set; }

        public string VendorSupplierName2Filter { get; set; }

    }
}