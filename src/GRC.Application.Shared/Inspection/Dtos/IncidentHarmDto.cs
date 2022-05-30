
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentHarmDto : EntityDto
    {
		public int? HarmId { get; set; }


		 public int? IncidentId { get; set; }

		 
    }
}