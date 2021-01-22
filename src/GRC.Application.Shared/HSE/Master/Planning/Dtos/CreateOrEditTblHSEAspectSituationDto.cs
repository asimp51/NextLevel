
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class CreateOrEditTblHSEAspectSituationDto : EntityDto<int?>
    {

		[Required]
		public string AspectSituationName { get; set; }
		
		

    }
}