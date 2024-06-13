using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskPostMitigationForEditOutput
    {
        public CreateOrEditRiskPostMitigationDto RiskPostMitigation { get; set; }

        public string RiskHazardDescription { get; set; }

    }
}