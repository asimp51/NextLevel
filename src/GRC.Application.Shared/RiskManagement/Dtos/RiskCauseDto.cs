using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskCauseDto : EntityDto
    {
        public string Cause { get; set; }

        public int? RiskHazardId { get; set; }

    }
}