
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class CreateOrEditTblHSEWorkPermitStatusDto : EntityDto<int?>
    {

		[Required]
		public string WorkPermitStatusName { get; set; }
		
		

    }
}