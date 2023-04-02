using System;
using Abp.Application.Services.Dto;

namespace GRC.MOC.Dtos
{
    public class RiskIdentificationDto : EntityDto
    {
        public int? ControlLimit { get; set; }

        public string Remarks { get; set; }

        public int? RiskCategoryId { get; set; }

        public int? ManagementOfChangeId { get; set; }

    }
}