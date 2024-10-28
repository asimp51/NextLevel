
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentTreatmentDto : EntityDto
    {
		public string Name { get; set; }

		public string Description { get; set; }

        public virtual bool IsStatic { get; set; }


    }
}