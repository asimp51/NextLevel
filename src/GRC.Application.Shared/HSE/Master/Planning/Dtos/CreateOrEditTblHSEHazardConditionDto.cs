
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class CreateOrEditTblHSEHazardConditionDto : EntityDto<int?>
    {

		[Required]
		public string HazardConditionName { get; set; }
		
		

    }
}