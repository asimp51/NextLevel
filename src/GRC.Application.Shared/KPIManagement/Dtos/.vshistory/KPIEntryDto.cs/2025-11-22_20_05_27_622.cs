using System;
using Abp.Application.Services.Dto;

namespace GRC.KPIManagement.Dtos
{
    public class KPIEntryDto : EntityDto
    {
        public decimal? DataValue { get; set; }
        public decimal? TargetValue { get; set; }

        public DateTime EntryDate { get; set; }

        public string Frequency { get; set; }

        public int? KPIId { get; set; }
        public string FormattedDate { get; set; }


    }
}