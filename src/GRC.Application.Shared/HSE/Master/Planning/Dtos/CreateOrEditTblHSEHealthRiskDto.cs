
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class CreateOrEditTblHSEHealthRiskDto : EntityDto<int?>
    {

		[Required]
		public string HealthRisk { get; set; }
		
		

    }
}