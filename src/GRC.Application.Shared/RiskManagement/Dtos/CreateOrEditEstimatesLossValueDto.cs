using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditEstimatesLossValueDto : EntityDto<int?>
    {

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public decimal Amount { get; set; }

    }
}