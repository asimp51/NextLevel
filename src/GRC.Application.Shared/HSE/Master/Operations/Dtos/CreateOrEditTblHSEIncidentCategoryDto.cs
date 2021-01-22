
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class CreateOrEditTblHSEIncidentCategoryDto : EntityDto<int?>
    {

		[Required]
		public string IncidentCategoryName { get; set; }
		
		

    }
}