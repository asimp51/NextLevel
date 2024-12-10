using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class EstimatedLossValueDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public int Amount { get; set; }
        public int InherentEL { get; set; }
        public int CurrentEL { get; set; }
        public int ResidualEL { get; set; }
        public int ICRiskFactor { get; set; }
        public int CRRiskFactor { get; set; }
        public int IRRiskFactor { get; set; }

    }
}