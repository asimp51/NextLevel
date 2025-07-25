using Abp.Application.Services.Dto;
using System;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllERMAssessmentsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string TitleFilter { get; set; }

        public string TeamFilter { get; set; }

        public int? MaxImmatureFilter { get; set; }
        public int? MinImmatureFilter { get; set; }

        public int? MaxOptimisedFilter { get; set; }
        public int? MinOptimisedFilter { get; set; }

        public int? MaxManagedFilter { get; set; }
        public int? MinManagedFilter { get; set; }

        public int? MaxPerformedFilter { get; set; }
        public int? MinPerformedFilter { get; set; }

        public int? MaxAwareFilter { get; set; }
        public int? MinAwareFilter { get; set; }

        public string NotesFilter { get; set; }

        public string OrganizationUnitDisplayNameFilter { get; set; }

    }
}