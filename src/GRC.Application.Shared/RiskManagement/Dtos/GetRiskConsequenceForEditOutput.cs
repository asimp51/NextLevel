using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskConsequenceForEditOutput
    {
        public CreateOrEditRiskConsequenceDto RiskConsequence { get; set; }

        public string RiskHazardDescription { get; set; }

    }
}