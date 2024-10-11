using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskPostMitigationDto : EntityDto<int?>
    {

        public string Description { get; set; }

        public int? RiskHazardId { get; set; }
        public virtual int? Type { get; set; }


    }
}