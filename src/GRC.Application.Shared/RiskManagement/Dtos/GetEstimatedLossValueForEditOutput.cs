using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetEstimatedLossValueForEditOutput
    {
        public CreateOrEditEstimatedLossValueDto EstimatedLossValue { get; set; }

    }
}