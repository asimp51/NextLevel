using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class ERGatewayDto : EntityDto
    {
        public string Category { get; set; }

        public string JsonQuestions { get; set; }

        public bool IsPublish { get; set; }

    }
}