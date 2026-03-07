using Abp.Application.Services.Dto;
using System;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetAllSalesVisitsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public DateTime? MaxVisitDateFilter { get; set; }
        public DateTime? MinVisitDateFilter { get; set; }

        public int? MaxVisitTypeFilter { get; set; }
        public int? MinVisitTypeFilter { get; set; }

        public int? MaxOutcomeFilter { get; set; }
        public int? MinOutcomeFilter { get; set; }

        public string NotesFilter { get; set; }

        public string UserNameFilter { get; set; }

        public string SalesCompanyNameFilter { get; set; }

        public int? SalesCompanyIdFilter { get; set; }

    }
}