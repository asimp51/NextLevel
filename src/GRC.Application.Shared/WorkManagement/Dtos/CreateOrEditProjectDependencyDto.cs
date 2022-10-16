
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.WorkManagement.Dtos
{
    public class CreateOrEditProjectDependencyDto : EntityDto<int?>
    {

		public int? Type { get; set; }
		
		
		public string Dependency { get; set; }
		
		
		 public int? ProjectId { get; set; }
		 
		 
    }
}