using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.OrganizationContext.Dtos
{
    public class GetContextOfOrganizationForEditOutput
    {
		public List<CreateOrEditContextOfOrganizationDto> ContextOfOrganization { get; set; }


    }
}