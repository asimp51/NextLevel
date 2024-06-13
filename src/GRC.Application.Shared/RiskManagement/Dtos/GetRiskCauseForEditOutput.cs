using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskCauseForEditOutput
    {
        public CreateOrEditRiskCauseDto RiskCause { get; set; }

        public string RiskHazardDescription { get; set; }

    }
}