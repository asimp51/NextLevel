using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskTypeExampleDto : EntityDto<int?>
    {

        public string Example { get; set; }

        public int? RiskTypeId { get; set; }

    }
}