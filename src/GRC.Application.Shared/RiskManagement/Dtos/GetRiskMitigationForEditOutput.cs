using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskMitigationForEditOutput
    {
		public CreateOrEditRiskMitigationDto RiskMitigation { get; set; }

		public string RiskHazardDescription { get; set;}


    }
}