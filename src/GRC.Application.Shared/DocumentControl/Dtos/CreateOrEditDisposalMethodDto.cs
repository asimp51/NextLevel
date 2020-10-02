
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class CreateOrEditDisposalMethodDto : EntityDto<int?>
    {

		public string DisposalMethodName { get; set; }
		
		

    }
}