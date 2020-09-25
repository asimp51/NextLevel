
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Test.Dtos
{
    public class CreateOrEditTbltestDto : EntityDto<int?>
    {

		public string Name { get; set; }
		
		

    }
}