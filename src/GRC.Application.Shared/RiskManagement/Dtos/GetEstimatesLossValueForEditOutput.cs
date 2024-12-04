using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetEstimatesLossValueForEditOutput
    {
        public CreateOrEditEstimatesLossValueDto EstimatesLossValue { get; set; }

    }
}