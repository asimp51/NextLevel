
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditInjuryNatureDto : EntityDto<int?>
    {

		public string InjuryNatureName { get; set; }
		
		
		public string Description { get; set; }
		
		

    }
}