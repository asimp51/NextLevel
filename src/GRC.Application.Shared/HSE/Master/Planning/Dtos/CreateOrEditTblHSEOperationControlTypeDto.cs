
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class CreateOrEditTblHSEOperationControlTypeDto : EntityDto<int?>
    {

		[Required]
		public string OperationControlTypeName { get; set; }
		
		

    }
}