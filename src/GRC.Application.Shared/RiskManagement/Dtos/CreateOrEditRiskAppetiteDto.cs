using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskAppetiteDto : EntityDto<int?>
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