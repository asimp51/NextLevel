using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskActivityForEditOutput
    {
		public CreateOrEditRiskActivityDto RiskActivity { get; set; }

		public string RiskTitle { get; set;}


    }
}