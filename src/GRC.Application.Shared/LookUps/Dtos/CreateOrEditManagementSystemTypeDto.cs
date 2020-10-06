
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditManagementSystemTypeDto : EntityDto<int?>
    {

		public string ManagementSystemName { get; set; }
		
		
		public string ManagementSystemShortName { get; set; }
		
		

    }
}