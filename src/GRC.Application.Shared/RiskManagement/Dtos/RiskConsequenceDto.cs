using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskConsequenceDto : EntityDto
    {
        public string Consequence { get; set; }

        public int? RiskHazardId { get; set; }

    }
}