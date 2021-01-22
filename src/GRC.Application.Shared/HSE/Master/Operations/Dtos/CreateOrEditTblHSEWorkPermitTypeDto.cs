
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class CreateOrEditTblHSEWorkPermitTypeDto : EntityDto<int?>
    {

		[Required]
		public string WorkPermitTypeName { get; set; }
		
		

    }
}