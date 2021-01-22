
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ISMS.Master.Dtos
{
    public class CreateOrEditTblITIncidentSubCategoryDto : EntityDto<int?>
    {

		[Required]
		public string IncidentSubCategory { get; set; }
		
		
		 public int IncidentCategoryId { get; set; }
		 
		 
    }
}