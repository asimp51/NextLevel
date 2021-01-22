
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.Master.Operations.Dtos
{
    public class CreateOrEditTblQMSChangeTypeDto : EntityDto<int?>
    {

		[Required]
		public string ChangeTypeName { get; set; }
		
		

    }
}