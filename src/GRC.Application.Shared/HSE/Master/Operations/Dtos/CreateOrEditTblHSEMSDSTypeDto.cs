
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class CreateOrEditTblHSEMSDSTypeDto : EntityDto<int?>
    {

		[Required]
		public string MSDSTypeName { get; set; }
		
		

    }
}