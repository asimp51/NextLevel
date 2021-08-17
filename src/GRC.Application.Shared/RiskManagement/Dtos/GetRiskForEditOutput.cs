using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskForEditOutput
    {
		public CreateOrEditRiskDto Risk { get; set; }

		public string OrganizationUnitDisplayName { get; set;}


    }
}