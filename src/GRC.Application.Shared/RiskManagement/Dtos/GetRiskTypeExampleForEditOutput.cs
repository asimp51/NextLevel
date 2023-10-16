using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskTypeExampleForEditOutput
    {
        public CreateOrEditRiskTypeExampleDto RiskTypeExample { get; set; }

        public string RiskTypeTitle { get; set; }

    }
}