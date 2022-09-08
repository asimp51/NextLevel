using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskControlForEditOutput
    {
		public CreateOrEditRiskControlDto RiskControl { get; set; }

		public string RiskHazardDescription { get; set;}


    }
}