using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskHazardResponsibiltyForEditOutput
    {
		public CreateOrEditRiskHazardResponsibiltyDto RiskHazardResponsibilty { get; set; }

		public string RiskHazardDescription { get; set;}

		public string UserName { get; set;}


    }
}