
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class InjuryClassificationDto : EntityDto
    {
		public string Name { get; set; }

		public string Description { get; set; }

        public virtual bool IsStatic { get; set; }


    }
}