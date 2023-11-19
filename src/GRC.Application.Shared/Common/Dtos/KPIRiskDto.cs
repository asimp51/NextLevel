using System;
using Abp.Application.Services.Dto;

namespace GRC.Common.Dtos
{
    public class KPIRiskDto : EntityDto
    {

        public int? KPIId { get; set; }

        public int? RiskId { get; set; }

    }
}