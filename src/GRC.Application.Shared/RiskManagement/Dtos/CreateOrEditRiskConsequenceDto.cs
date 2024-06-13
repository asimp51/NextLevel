using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskConsequenceDto : EntityDto<int?>
    {

        public string Consequence { get; set; }

        public int? RiskHazardId { get; set; }

    }
}