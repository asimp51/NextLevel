using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class GetKPIRiskForEditOutput
    {
        public CreateOrEditKPIRiskDto KPIRisk { get; set; }

        public string KPIKPIName { get; set; }

        public string RiskTitle { get; set; }

    }
}