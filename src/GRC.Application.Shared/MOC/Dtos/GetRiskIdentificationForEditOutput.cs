using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MOC.Dtos
{
    public class GetRiskIdentificationForEditOutput
    {
        public CreateOrEditRiskIdentificationDto RiskIdentification { get; set; }

        public string RiskCategoryTitle { get; set; }

        public string ManagementOfChangeDescription { get; set; }

    }
}