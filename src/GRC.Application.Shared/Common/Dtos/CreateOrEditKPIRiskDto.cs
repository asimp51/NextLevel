using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class CreateOrEditKPIRiskDto : EntityDto<int?>
    {

        public int?[] KPIIds { get; set; }

        public int?[] RiskIds { get; set; }

        public int? KPIId { get; set; }

        public int? RiskId { get; set; }

    }
}