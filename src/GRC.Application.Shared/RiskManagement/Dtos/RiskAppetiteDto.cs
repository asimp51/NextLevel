using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskAppetiteDto : EntityDto
    {
        public int? AppetiteId { get; set; }

        public string Qualitative { get; set; }

        public string Quantitative { get; set; }

        public string Custom { get; set; }

        public int? SelectedId { get; set; }

        public decimal? SliderValue { get; set; }

        public int? RiskTypeId { get; set; }

    }
}