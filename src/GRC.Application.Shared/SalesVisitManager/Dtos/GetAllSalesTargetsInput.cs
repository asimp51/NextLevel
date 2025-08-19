using Abp.Application.Services.Dto;
using System;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetAllSalesTargetsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public DateTime? MaxToFilter { get; set; }
        public DateTime? MinToFilter { get; set; }

        public DateTime? MaxFromFilter { get; set; }
        public DateTime? MinFromFilter { get; set; }

        public DateTime? MaxPeriodFilter { get; set; }
        public DateTime? MinPeriodFilter { get; set; }

        public int? MaxTargetTypeFilter { get; set; }
        public int? MinTargetTypeFilter { get; set; }

        public int? MaxVisitTargetFilter { get; set; }
        public int? MinVisitTargetFilter { get; set; }

        public int? MaxLeadTargetFilter { get; set; }
        public int? MinLeadTargetFilter { get; set; }

        public decimal? MaxRevenueTargetFilter { get; set; }
        public decimal? MinRevenueTargetFilter { get; set; }

        public int? MaxVisitAchievedFilter { get; set; }
        public int? MinVisitAchievedFilter { get; set; }

        public int? MaxLeadAchievedFilter { get; set; }
        public int? MinLeadAchievedFilter { get; set; }

        public decimal? MaxRevenueAchievedFilter { get; set; }
        public decimal? MinRevenueAchievedFilter { get; set; }

        public int? MaxStatusFilter { get; set; }
        public int? MinStatusFilter { get; set; }

        public string NotesFilter { get; set; }

        public string UserNameFilter { get; set; }

        public string SalesTeamNameFilter { get; set; }

    }
}