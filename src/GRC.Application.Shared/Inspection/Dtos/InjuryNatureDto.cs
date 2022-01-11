
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class InjuryNatureDto : EntityDto
    {
		public string InjuryNatureName { get; set; }

		public string Description { get; set; }



    }
}