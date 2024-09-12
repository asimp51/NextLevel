using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskPostMitigationDto : EntityDto
    {
        public string Description { get; set; }
        public int? Type { get; set; }

        public int? RiskHazardId { get; set; }

    }
}