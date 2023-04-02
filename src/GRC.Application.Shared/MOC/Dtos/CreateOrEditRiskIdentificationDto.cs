using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MOC.Dtos
{
    public class CreateOrEditRiskIdentificationDto : EntityDto<int?>
    {

        public int? ControlLimit { get; set; }

        public string Remarks { get; set; }

        public int? RiskCategoryId { get; set; }

        public int? ManagementOfChangeId { get; set; }

    }
}