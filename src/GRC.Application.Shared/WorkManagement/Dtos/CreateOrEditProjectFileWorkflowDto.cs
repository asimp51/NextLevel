
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.WorkManagement.Dtos
{
    public class CreateOrEditProjectFileWorkflowDto : EntityDto<int?>
    {

		public string Comment { get; set; }
		
		
		public int? Status { get; set; }
		
		
		 public long? UserId { get; set; }
		 
		 		 public int? ProjectFileId { get; set; }
		 
		 
    }
}