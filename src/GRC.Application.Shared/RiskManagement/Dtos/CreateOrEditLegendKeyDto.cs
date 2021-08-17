
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditLegendKeyDto : EntityDto<int?>
    {

		public string Name { get; set; }
		
		
		public string Description { get; set; }
		
		
		public string Color { get; set; }
		
		
		public bool IsActive { get; set; }
		public bool IsReset { get; set; }


		public int? Min { get; set; }
		
		
		public int Max { get; set; }
		
		

    }
}