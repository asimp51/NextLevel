
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentClassificationDto : EntityDto
    {
		public string Name { get; set; }

		public string Description { get; set; }



    }
}