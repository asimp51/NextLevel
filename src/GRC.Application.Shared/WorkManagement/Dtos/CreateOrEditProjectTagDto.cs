
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.WorkManagement.Dtos
{
    public class CreateOrEditProjectTagDto : EntityDto<int?>
    {

		public string Tag { get; set; }
		
		
		 public int? ProjectId { get; set; }
		 
		 
    }
}