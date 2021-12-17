
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inpection.Dtos
{
    public class CreateOrEditIncidentAnalysisDto : EntityDto<int?>
    {

		public string Name { get; set; }
		
		
		public string FontIcon { get; set; }
		
		
		public string Description { get; set; }
		
		

    }
}