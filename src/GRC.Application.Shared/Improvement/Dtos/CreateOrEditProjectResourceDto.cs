
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Improvement.Dtos
{
    public class CreateOrEditProjectResourceDto : EntityDto<int?>
    {

		public string Description { get; set; }
		
		
		 public int? ImprovementProjectId { get; set; }
		 
		 		 public int? RequiredResouseId { get; set; }
		public string RequiredResouseName { get; set; }


	}
}