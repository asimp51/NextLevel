
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentUnsafeConditionDto : EntityDto<int?>
    {

		public string Name { get; set; }
		
		

    }
}