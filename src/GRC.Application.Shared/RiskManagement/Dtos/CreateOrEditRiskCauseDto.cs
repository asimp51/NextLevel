using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskCauseDto : EntityDto<int?>
    {

        public string Cause { get; set; }

        public int? RiskHazardId { get; set; }

    }
}