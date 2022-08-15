
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class SuggestedChangeDto : EntityDto
    {
		public string Name { get; set; }

		public string Description { get; set; }


		 public int? IncidentId { get; set; }

		 
    }
}