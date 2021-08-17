using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class GetHazardResponsibilityForEditOutput
    {
		public CreateOrEditHazardResponsibilityDto HazardResponsibility { get; set; }

		public string RiskHazardDescription { get; set;}

		public string UserName { get; set;}


    }
}