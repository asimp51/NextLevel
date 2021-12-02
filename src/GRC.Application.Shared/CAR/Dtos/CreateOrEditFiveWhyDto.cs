
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.CAR.Dtos
{
    public class CreateOrEditFiveWhyDto : EntityDto<int?>
    {

		public string Question { get; set; }
		
		
		public int ParentId { get; set; }
		
		
		public string Code { get; set; }
		
		
		public string Color { get; set; }
		
		

    }
}