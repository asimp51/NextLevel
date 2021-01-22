
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class CreateOrEditTblHSEAspectConditionDto : EntityDto<int?>
    {

		[Required]
		public string AspectConditionName { get; set; }
		
		

    }
}