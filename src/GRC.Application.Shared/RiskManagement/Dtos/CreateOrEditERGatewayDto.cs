using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditERGatewayDto : EntityDto<int?>
    {

        [Required]
        public string Category { get; set; }

        public string JsonQuestions { get; set; }

        public bool IsPublish { get; set; }

        public long? OrganizationUnitId { get; set; }

    }
}