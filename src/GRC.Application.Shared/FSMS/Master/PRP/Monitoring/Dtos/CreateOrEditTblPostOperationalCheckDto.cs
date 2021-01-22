
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.FSMS.Master.PRP.Monitoring.Dtos
{
    public class CreateOrEditTblPostOperationalCheckDto : EntityDto<int?>
    {

		[Required]
		public string ItemName { get; set; }
		
		

    }
}