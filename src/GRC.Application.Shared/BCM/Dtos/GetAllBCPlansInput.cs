using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBCPlansInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string TitleFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public string ScopeFilter { get; set; }

        public string ObjectiveFilter { get; set; }

        public string ResponsibilitiesFilter { get; set; }

        public string CriteriaFilter { get; set; }

        public string DisruptionJsonFilter { get; set; }

        public string LinkedProcessFilter { get; set; }

        public string RecoveryStrategiesFilter { get; set; }

        public string TeamsFilter { get; set; }

        public string TblTeamTeamNameFilter { get; set; }

        public string BCRevoveryStrategyTitleFilter { get; set; }

        public string BIProcessTitleFilter { get; set; }

    }
}