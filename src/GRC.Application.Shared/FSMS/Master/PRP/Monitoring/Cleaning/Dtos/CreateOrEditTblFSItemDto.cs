
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos
{
    public class CreateOrEditTblFSItemDto : EntityDto<int?>
    {

		[Required]
		public string Item { get; set; }
		
		

    }
}