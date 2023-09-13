using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskAppetiteForEditOutput
    {
        public CreateOrEditRiskAppetiteDto RiskAppetite { get; set; }

        public string RiskTypeTitle { get; set; }

    }
}