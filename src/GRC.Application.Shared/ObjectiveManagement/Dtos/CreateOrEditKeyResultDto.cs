
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditKeyResultDto : EntityDto<int?>
    {

		[Required]
		public string Title { get; set; }
		
		
		public int Status { get; set; }
		
		
		public string Score { get; set; }
		
		
		public DateTime DueDate { get; set; }
		
		
		public int ResultType { get; set; }
		
		
		public string ResultTypeName { get; set; }
		
		
		public string StartValue { get; set; }
		
		
		public string TargetValue { get; set; }
		
		
		public int Progress { get; set; }
		
		
		 public int ObjectiveId { get; set; }
		 
		 		 public long UserId { get; set; }
		 
		 
    }
}