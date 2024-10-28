
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentUnsafePeopleDto : EntityDto
    {
		public string Name { get; set; }
        public virtual bool IsStatic { get; set; }



    }
}