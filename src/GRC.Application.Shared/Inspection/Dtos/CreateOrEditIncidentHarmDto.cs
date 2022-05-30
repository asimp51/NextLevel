
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentHarmDto : EntityDto<int?>
    {

		public int? HarmId { get; set; }
		
		
		 public int? IncidentId { get; set; }
		 
		 
    }
}