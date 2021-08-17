using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskHazardForEditOutput
    {
		public CreateOrEditRiskHazardDto RiskHazard { get; set; }

		public string RiskImpactTitle { get; set;}

		public string RiskTypeTitle { get; set;}


    }
}