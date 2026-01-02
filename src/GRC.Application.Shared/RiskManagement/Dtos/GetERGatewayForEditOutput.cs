using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetERGatewayForEditOutput
    {
        public CreateOrEditERGatewayDto ERGateway { get; set; }

    }
}