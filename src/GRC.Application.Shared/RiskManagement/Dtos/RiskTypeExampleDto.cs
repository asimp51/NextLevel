using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskTypeExampleDto : EntityDto
    {
        public string Example { get; set; }

        public int? RiskTypeId { get; set; }

    }
}