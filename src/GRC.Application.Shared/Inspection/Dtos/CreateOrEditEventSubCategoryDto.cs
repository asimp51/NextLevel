
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditEventSubCategoryDto : EntityDto<int?>
    {

		public string SubCategory { get; set; }
		
		
		public int? EventId { get; set; }
		
		

    }
}