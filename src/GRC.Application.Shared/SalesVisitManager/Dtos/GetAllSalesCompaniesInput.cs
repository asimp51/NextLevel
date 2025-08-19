using Abp.Application.Services.Dto;
using System;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetAllSalesCompaniesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string NameFilter { get; set; }

        public string AddressFilter { get; set; }

        public string ContactPersonFilter { get; set; }

        public string DesignationFilter { get; set; }

        public string PhoneFilter { get; set; }

        public string EmailFilter { get; set; }

        public int? MaxInterestLevelFilter { get; set; }
        public int? MinInterestLevelFilter { get; set; }

        public double? MaxLatitudeFilter { get; set; }
        public double? MinLatitudeFilter { get; set; }

        public double? MaxLongitudeFilter { get; set; }
        public double? MinLongitudeFilter { get; set; }

        public DateTime? MaxLastVisitDateFilter { get; set; }
        public DateTime? MinLastVisitDateFilter { get; set; }

        public string NotesFilter { get; set; }

        public int? IsActiveFilter { get; set; }

        public string SalesAreaNameFilter { get; set; }

        public string SalesCompanyTypeNameFilter { get; set; }

    }
}