
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.FSMS.Master.Recal.Dtos
{
    public class CreateOrEditTblFSUnitDto : EntityDto<int?>
    {

		[Required]
		public string Unit { get; set; }
		
		

    }
}