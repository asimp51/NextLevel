using Abp.Application.Services.Dto;
using System;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllRiskAppetitesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public int? MaxAppetiteIdFilter { get; set; }
        public int? MinAppetiteIdFilter { get; set; }

        public string QualitativeFilter { get; set; }

        public string QuantitativeFilter { get; set; }

        public string CustomFilter { get; set; }

        public int? MaxSelectedIdFilter { get; set; }
        public int? MinSelectedIdFilter { get; set; }

        public decimal? MaxSliderValueFilter { get; set; }
        public decimal? MinSliderValueFilter { get; set; }

        public string RiskTypeTitleFilter { get; set; }

    }
}