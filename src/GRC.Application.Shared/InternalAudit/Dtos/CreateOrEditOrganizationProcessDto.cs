
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditOrganizationProcessDto : EntityDto<int?>
    {

		public string OrganizationProcessName { get; set; }
		
		

    }
}