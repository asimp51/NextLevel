using Abp.Application.Services.Dto;
using System;

namespace GRC.KPIManagement.Dtos
{
    public class GetAllKPIEntriesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public decimal? MaxDataValueFilter { get; set; }
        public decimal? MinDataValueFilter { get; set; }

        public DateTime? MaxEntryDateFilter { get; set; }
        public DateTime? MinEntryDateFilter { get; set; }

        public string FrequencyFilter { get; set; }

        public string KPIKPINameFilter { get; set; }

    }
}