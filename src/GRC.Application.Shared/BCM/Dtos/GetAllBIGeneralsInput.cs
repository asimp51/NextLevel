using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBIGeneralsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string DescriptionFilter { get; set; }

        public string PeakPeriodFilter { get; set; }

        public string MinimumLevelFilter { get; set; }

        public string PrimaryLocationFilter { get; set; }

        public int? MaxIsRemoteWorkPosibbleFilter { get; set; }
        public int? MinIsRemoteWorkPosibbleFilter { get; set; }

        public string TeamsFilter { get; set; }

        public int? MaxFTEMaxFilter { get; set; }
        public int? MinFTEMaxFilter { get; set; }

        public int? MaxFTEMinFilter { get; set; }
        public int? MinFTEMinFilter { get; set; }

        public string UserNameFilter { get; set; }

        public string BIProcessTitleFilter { get; set; }

    }
}