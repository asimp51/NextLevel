
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditLTProcessDto : EntityDto<int?>
    {

		public long DeparmentId { get; set; }
		
		
		public string ProcessName { get; set; }
		
		

    }
}