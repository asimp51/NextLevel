using Abp.Application.Services.Dto;
using System;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllRiskCausesForExcelInput
    {
        public string Filter { get; set; }

        public string CauseFilter { get; set; }

        public string RiskHazardDescriptionFilter { get; set; }

    }
}