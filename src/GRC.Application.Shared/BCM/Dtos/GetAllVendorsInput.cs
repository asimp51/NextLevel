using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllVendorsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string SupplierNameFilter { get; set; }

        public string ServicesFilter { get; set; }

        public int? MaxLocationFilter { get; set; }
        public int? MinLocationFilter { get; set; }

        public int? MaxIsCriticalFilter { get; set; }
        public int? MinIsCriticalFilter { get; set; }

        public string PrimaryAddressFilter { get; set; }

        public string SecondaryAddressFilter { get; set; }

        public string PrimaryContactPersonFilter { get; set; }

        public string SecondaryContactPersonFilter { get; set; }

        public string PrimaryPhoneFilter { get; set; }

        public string SecondaryPhoneFilter { get; set; }

        public string PrimaryEmailFilter { get; set; }

        public string SecondaryEmailFilter { get; set; }

        public string TaxIdFilter { get; set; }

    }
}