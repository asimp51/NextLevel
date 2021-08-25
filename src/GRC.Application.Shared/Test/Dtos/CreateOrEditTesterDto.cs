
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Test.Dtos
{
    public class CreateOrEditTesterDto : EntityDto<int?>
    {

		public string Description { get; set; }
		
		
		public string Color { get; set; }
		
		
		public string Code { get; set; }
		
		
		public int? ParentId { get; set; }
		
		

    }
}