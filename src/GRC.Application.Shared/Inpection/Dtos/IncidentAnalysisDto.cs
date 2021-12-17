
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inpection.Dtos
{
    public class IncidentAnalysisDto : EntityDto
    {
		public string Name { get; set; }

		public string FontIcon { get; set; }

		public string Description { get; set; }



    }
}