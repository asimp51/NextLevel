
using System;
using Abp.Application.Services.Dto;

namespace GRC.OrganizationContext.Dtos
{
    public class ContextOfOrganizationDto : EntityDto
    {
		public string Question { get; set; }

		public string Answer { get; set; }



    }
}