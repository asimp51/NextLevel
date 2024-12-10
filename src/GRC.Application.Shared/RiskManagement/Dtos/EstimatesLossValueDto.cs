using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class EstimatesLossValueDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public decimal Amount { get; set; }

    }
}