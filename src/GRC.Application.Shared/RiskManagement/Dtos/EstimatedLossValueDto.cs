using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class EstimatedLossValueDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public decimal Amount { get; set; }


    }
}