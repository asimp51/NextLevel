using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BIGeneralDto : EntityDto
    {
        public string Description { get; set; }

        public string PeakPeriod { get; set; }

        public string MinimumLevel { get; set; }

        public string PrimaryLocation { get; set; }

        public int? IsRemoteWorkPosibble { get; set; }

        public string Teams { get; set; }

        public int? FTEMax { get; set; }

        public int? FTEMin { get; set; }

        public long? ProcessOwner { get; set; }

        public int? BIProcessId { get; set; }

    }
}