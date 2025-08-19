using Abp.Application.Services.Dto;
using System;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetAllSalesVisitServicesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public int? IsDiscussedFilter { get; set; }

        public string NotesFilter { get; set; }

        public string SalesVisitNotesFilter { get; set; }

        public string SalesServiceNameFilter { get; set; }

    }
}