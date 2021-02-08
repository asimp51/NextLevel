
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentCategoryDto : EntityDto<int?>
    {

		[Required]
		public string CategoryName { get; set; }
		
		

    }
}