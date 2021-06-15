
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditRequiredResouseDto : EntityDto<int?>
    {

		public string Title { get; set; }
		
		
		public string Description { get; set; }
		
		

    }
}